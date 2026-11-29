using BTB.Core.Base;
using BTB.Core.Dialogs;
using BTB.Core.Localization;
using BTB.Core.Navigation;
using BTB.Core.Theme;
using BTB.Data.Entities;
using BTB.Features.Navigation;
using BTB.Features.Users;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BTB.Core
{
    public partial class MainViewModel : LocalizedViewModelBase
    {

        #region Private fields
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<MainViewModel> _logger;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;
        #endregion

        #region Public properties
        [ObservableProperty]
        private ApplicationState _applicationState;
        public ThemeViewModel ThemeViewModel { get; }
        public LocalizationViewModel LocalizationViewModel { get; }
        public NavigationViewModel NavigationViewModel { get; }
        public bool IsLoggedIn => ApplicationState.IsLoggedIn;
        public string UserNameDisplay => ApplicationState.CurrentUser?.FullName ?? "Guest";
        public bool ShowUserName => ApplicationState.Build.AuthenticationEnabled && ApplicationState.IsAuthenticationRequired && ApplicationState.IsLoggedIn;
        public bool ShowLoginButton => ApplicationState.Build.AuthenticationEnabled && ApplicationState.IsAuthenticationRequired && !ApplicationState.IsLoggedIn;
        public bool ShowLogoutButton => ApplicationState.Build.AuthenticationEnabled && ApplicationState.IsAuthenticationRequired && ApplicationState.IsLoggedIn;
        #endregion

        // Constructor
        public MainViewModel(
            IServiceProvider serviceProvider,
            ILocalizationService localization,
            ThemeViewModel theme,
            NavigationViewModel navigationViewModel,
            ILogger<MainViewModel> logger,
            LocalizationViewModel localizationViewModel,
            IDialogService dialogService,
            INavigationService navigationService,
            ApplicationState applicationState)
        : base(localization)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _navigationService = navigationService;
            _dialogService = dialogService;

            _applicationState = applicationState;
            _applicationState.CurrentUserChanged += OnCurrentUserChanged;

            ThemeViewModel = theme;
            NavigationViewModel = navigationViewModel;
            LocalizationViewModel = localizationViewModel;
        }

        #region Events
        /// <summary>
        /// Updates user properties and navigates to the dashboard when the user is logged out.
        /// </summary>
        private async void OnCurrentUserChanged(object? sender, EventArgs e)
        {
            OnPropertyChanged(nameof(UserNameDisplay));
            OnPropertyChanged(nameof(IsLoggedIn));
            OnPropertyChanged(nameof(ShowUserName));
            OnPropertyChanged(nameof(ShowLoginButton));
            OnPropertyChanged(nameof(ShowLogoutButton));

            if (!ApplicationState.IsLoggedIn)
            {
                await _navigationService.NavigateAsync("dashboard");
            }
        }
        #endregion

        #region Commands
        /// <summary>
        /// Displays the login dialog.
        /// </summary>
        [RelayCommand]
        private async Task LoginAsync()
        {
            UserLoginViewModel? userLoginViewModel = _serviceProvider.GetRequiredService<UserLoginViewModel>();

            await _dialogService.Show(
                userLoginViewModel,
                Translate["Features.Users.Login"],
                new DialogOptions
                {
                    PrimaryButtonText = Translate["Features.Users.Login"],
                    PrimaryButtonValidation = userLoginViewModel.ValidateLoginAsync
                });
        }

        [RelayCommand]
        /// <summary>
        /// Log out the current user.
        /// </summary>
        private async Task LogoutAsync()
        {
            User? user = ApplicationState.CurrentUser;
            ApplicationState.Logout();
            _logger.LogDebug("User {UserId} logged out.", user?.UserName);
        }
        #endregion
    }
}