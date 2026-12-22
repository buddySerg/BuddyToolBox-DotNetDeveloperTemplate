using System.Globalization;
using System.Windows;
using System.Windows.Threading;

using BTB.Core;
using BTB.Core.Enums;
using BTB.Core.Helpers;
using BTB.Core.Navigation;
using BTB.Core.Repositories;
using BTB.Core.Results;
using BTB.Core.Settings;
using BTB.Data;
using BTB.Data.Database;
using BTB.Features;
using BTB.Features.Core;
using BTB.Features.Navigation;
using BTB.Features.SplashScreen;
using BTB.Services;
using BTB.Services.Authentication;
using BTB.Services.Dialogs;
using BTB.Services.Localization;
using BTB.Services.Theme;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Serilog;

namespace BTB;

public partial class App : Application
{
    #region Private Fields
    /// <summary>
    /// The application host.
    /// </summary>
    private IHost? _host;

    /// <summary>
    /// Splash screen delay in milliseconds.
    /// </summary>
    private const int SplashScreenDelay = 300;

    /// <summary>
    /// HTTP client timeout in seconds.
    /// </summary>
    private const int HttpClientTimeout = 10;

    /// <summary>
    /// Prevents a dialog flood if the same UI exception is thrown repeatedly
    /// </summary>
    private bool _isShowingErrorDialog;
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets the service provider for the initialized host.
    /// </summary>
    public IServiceProvider Services => _host?.Services ?? throw new InvalidOperationException("Host not initialized.");
    #endregion

    /// <summary>
    /// Initializes the application host and starts the application.
    /// </summary>
    protected override async void OnStartup(StartupEventArgs e)
    {
        SplashWindow? splashWindow = null;

        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        try
        {
            ApplicationEnvironment.EnsureDirectories();

            // Bootstrap logger: captures errors that happen before the host (and the configured Serilog logger) exists.
            // Requires the Serilog.Sinks.File package. The configured logger replaces it once the host is built.
            Log.Logger = new LoggerConfiguration().WriteTo.File(ApplicationEnvironment.LogFile, rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7).CreateBootstrapLogger();

            RegisterGlobalExceptionHandlers();

            // The default builder already loads appsettings.json, appsettings.{Environment}.json and environment variables.
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
            {
                ContentRootPath = AppContext.BaseDirectory
            });

            ConfigureConfigurationAndSettings(builder);
            ConfigureLogging(builder);
            ConfigureServices(builder);
            ConfigureDatabase(builder);

            _host = builder.Build();
            await _host.StartAsync();

            // Everything the splash screen needs (theme, language) is applied before the splash is created.
            IUserSettingsService userSettingsService = _host.Services.GetRequiredService<IUserSettingsService>();
            await userSettingsService.LoadAsync();
            _host.Services.GetRequiredService<IThemeService>().SetTheme(userSettingsService.CurrentSettings.Theme);
            _host.Services.GetRequiredService<ILocalizationService>().SetCulture(ResolveCulture(userSettingsService.CurrentSettings.UiCulture));

            splashWindow = _host.Services.GetRequiredService<SplashWindow>();
            await ConfigureAndStartApplication(splashWindow);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application startup failed. BaseDirectory: {Path}", AppContext.BaseDirectory);

            // Close the splash first so it cannot cover the error dialog.
            splashWindow?.Close();
            MessageBox.Show(
                "Application startup failed.\n\nSee log file for details.",
                "Application startup error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    #region Events
    /// <summary>
    /// Registers handlers that log exceptions which are not caught anywhere else (UI thread, background threads, unobserved tasks).
    /// </summary>
    private void RegisterGlobalExceptionHandlers()
    {
        // DispatcherUnhandledException - WPF UI thread
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        // AppDomain.UnhandledException - Last - chance unhandled exceptions
        AppDomain.CurrentDomain.UnhandledException += OnAppDomainUnhandledException;

        // TaskScheduler.UnobservedTaskException - Unobserved task failures
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Fatal(e.Exception, "Unhandled exception on the UI thread.");

#if DEBUG
        e.Handled = false;
#else
        e.Handled = true;

        if (_isShowingErrorDialog)
        {
            Shutdown(-1);
            return;
        }

        _isShowingErrorDialog = true;

        try
        {
            MessageBox.Show(
                "An unexpected error occurred.\n\nThe application will close.",
                "Unexpected error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            _isShowingErrorDialog = false;
            Shutdown(-1);
        }
#endif
    }

    private static void OnAppDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        Log.Fatal(e.ExceptionObject as Exception, "Unhandled exception. Terminating: {IsTerminating}", e.IsTerminating);

        if (e.IsTerminating)
        {
            Log.CloseAndFlush();
        }
    }

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unobserved task exception.");
        e.SetObserved();
    }
    #endregion

    #region Private Methods

    /// <summary>
    /// Configures application settings and validates them during startup.  
    /// </summary>
    private static void ConfigureConfigurationAndSettings(HostApplicationBuilder builder)
    {
        // Application Settings ( appsettings.json in the root of the project )
        builder.Services.AddOptions<ApplicationSettings>()
            .Bind(builder.Configuration)
            .Validate(settings => settings.AppSettings is { MaxItems: >= 1 and <= 10000 }, "ApplicationSettings: MaxItems must be between 1 and 10000.")
            .ValidateOnStart();
    }

    /// <summary>
    /// Configures Serilog as the application's single logging pipeline.
    /// </summary>
    /// <remarks>Removes the default logging providers and adds Serilog using application configuration and service dependencies.</remarks>
    private static void ConfigureLogging(HostApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();

        builder.Services.AddSerilog((services, configuration) =>
            configuration
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(services)
        );
    }

    /// <summary>
    /// Configures the services for the application.
    /// </summary>
    private static void ConfigureServices(HostApplicationBuilder builder)
    {
        IServiceCollection services = builder.Services;

        // Register HttpRepository for API calls, with a base address and timeout configured from application settings.
        services.AddHttpClient<IHttpRepository, HttpRepository>(client =>
        {
            client.BaseAddress = new Uri(ApplicationBuildInfo.ApiUrl);
            client.Timeout = TimeSpan.FromSeconds(HttpClientTimeout);
        });

        // Register the JSON repository for user settings.
        services.AddSingleton<IJsonFileRepository<UserSettings>>(sp =>
        {
            ILogger<JsonFileRepository<UserSettings>> logger = sp.GetRequiredService<ILogger<JsonFileRepository<UserSettings>>>();
            return new JsonFileRepository<UserSettings>(ApplicationEnvironment.UserSettingsFile, logger);
        });
        services.AddSingleton<IUserSettingsService, UserSettingsService>();

        // Register Application State
        services.AddSingleton<ApplicationState>();

        // DPAPI (Data Protection API)
        services.AddSingleton<IEncryptionService, DpapiEncryptionService>();

        // Database
        services.AddTransient<DatabaseUpdateService>();
        services.AddSingleton<IConnectionStringFactory, SqlConnectionStringFactory>();

        // Localization
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<LocalizationViewModel>();

        // Theme
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<ThemeViewModel>();

        // Dialogs
        services.AddSingleton<IDialogService, DialogService>();

        // Services
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<IAuthenticationService, AuthenticationService>();

        // Navigation
        services.AddNavigation();

        // SplashScreen
        services.AddSingleton<SplashViewModel>();
        services.AddTransient<SplashWindow>();

        // UI
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        // Features
        services.AddFeatures();
    }

    /// <summary>
    /// Configures the SQL Server database context factory.
    /// </summary>
    /// <remarks>
    /// The factory is registered as transient to allow newly resolved factory instances to use the current connection settings.
    /// Existing factory instances retain their configured options.
    /// </remarks>
    private static void ConfigureDatabase(HostApplicationBuilder builder)
    {
        builder.Services.AddDbContextFactory<AppDbContext>(
              (sp, options) =>
              {
                  IOptionsMonitor<ApplicationSettings> settingsMonitor = sp.GetRequiredService<IOptionsMonitor<ApplicationSettings>>();
                  IConnectionStringFactory factory = sp.GetRequiredService<IConnectionStringFactory>();
                  string connectionString = factory.Create(settingsMonitor.CurrentValue.Sql);

                  options.UseSqlServer(connectionString, sql =>
                  {
                      sql.EnableRetryOnFailure(
                          maxRetryCount: 5,
                          maxRetryDelay: TimeSpan.FromSeconds(10),
                          errorNumbersToAdd: null);
                      sql.CommandTimeout(30);
                  });
#if DEBUG
                  options.EnableDetailedErrors();
                  options.UseLoggerFactory(sp.GetRequiredService<ILoggerFactory>());
                  options.EnableSensitiveDataLogging();
#endif
              },
              lifetime: ServiceLifetime.Transient);
    }

    /// <summary>
    /// Configures application state and startup services, then opens the main window.
    /// </summary>
    private async Task ConfigureAndStartApplication(SplashWindow? splash)
    {
        if (_host == null)
        {
            return;
        }

        // Show Splash Screen
        SplashViewModel splashViewModel = _host.Services.GetRequiredService<SplashViewModel>();
        splash?.Show();
        await splashViewModel.UpdateStatusAsync(StartupStep.InitialisingApplication, 30);

        // Database migrations
        try
        {
            await splashViewModel.UpdateStatusAsync(StartupStep.UpdatingDatabase, 60);
            DatabaseUpdateService databaseUpdateService = _host.Services.GetRequiredService<DatabaseUpdateService>();
            await databaseUpdateService.UpdateAsync();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Database connection failed.");
            splash?.Close();
            MessageBox.Show("Database connection failed.\n\nSee log file for details.", "Database connection error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(-1);
            return;
        }

        // Set IsAuthenticationRequired of Application State 
        ApplicationState applicationState = _host.Services.GetRequiredService<ApplicationState>();
        applicationState.IsAuthenticationRequired = ApplicationBuildInfo.AuthenticationEnabled;
        if (applicationState.IsAuthenticationRequired)
        {
            IUserService userService = _host.Services.GetRequiredService<IUserService>();
            Result<bool> isLoginRequired = await userService.IsLoginRequiredAsync();
            if (isLoginRequired.IsSuccess)
            {
                applicationState.IsAuthenticationRequired = isLoginRequired.Value;
            }
            else
            {
                // Fail closed: Login is still required
                Log.Error("Could not determine whether a login is required. Keeping authentication enabled.");
            }
        }

        // MainWindow and MainViewModel
        await splashViewModel.UpdateStatusAsync(StartupStep.StartingApplication, 90);
        MainWindow window = _host.Services.GetRequiredService<MainWindow>();
        MainWindow = window;
        ShutdownMode = ShutdownMode.OnMainWindowClose;

        // Show the main window
        window.Show();

        await Task.Delay(SplashScreenDelay);
        splash?.Close();

        if (ApplicationBuildInfo.AuthenticationEnabled)
        {
            IAuthenticationService authenticationService = _host.Services.GetRequiredService<IAuthenticationService>();
            if (await authenticationService.IsAuthenticationRequiredAsync())
            {
                bool isLoginSuccessful = await authenticationService.ShowLoginAsync();

                if (!isLoginSuccessful)
                {
                    Shutdown(-1);
                    return;
                }
            }
        }

        // Navigate to the dashboard.
        INavigationService navigationService = _host.Services.GetRequiredService<INavigationService>();
        await navigationService.NavigateAsync("dashboard");
    }

    /// <summary>
    /// Returns the culture for the given name, or the current UI culture if the name is empty or unknown.
    /// </summary>
    private static CultureInfo ResolveCulture(string? cultureName)
    {
        if (string.IsNullOrWhiteSpace(cultureName))
        {
            return CultureInfo.CurrentUICulture;
        }

        try
        {
            return CultureInfo.GetCultureInfo(cultureName);
        }
        catch (CultureNotFoundException ex)
        {
            Log.Warning(ex, "Unknown UI culture '{Culture}' in user settings. Falling back to the current UI culture.", cultureName);
            return CultureInfo.CurrentUICulture;
        }
    }

    #endregion

    /// <summary>
    /// Shuts down the application host and logging, unregisters application exception handlers, and completes application exit.
    /// </summary>
    protected override void OnExit(ExitEventArgs e)
    {
        try
        {
            if (_host is not null)
            {
                try
                {
                    Task.Run(() =>
                        _host.StopAsync(TimeSpan.FromSeconds(5)))
                        .GetAwaiter()
                        .GetResult();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Application host shutdown failed.");
                }
                finally
                {
                    _host.Dispose();
                    _host = null;
                }
            }
        }
        finally
        {
            DispatcherUnhandledException -= OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException -= OnAppDomainUnhandledException;
            TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;

            Log.CloseAndFlush();

            base.OnExit(e);
        }
    }
}