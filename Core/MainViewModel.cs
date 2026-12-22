using BTB.Core.Base;
using BTB.Core.Navigation;
using BTB.Features.Core;
using BTB.Features.Navigation;
using BTB.Services.Authentication;
using BTB.Services.Localization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Microsoft.Extensions.Logging;

namespace BTB.Core
{
    public partial class MainViewModel : LocalizedViewModelBase
    {

        #region Private fields
        private readonly ILogger<MainViewModel> _logger;
        private readonly INavigationService _navigationService;
        private readonly IAuthenticationService _authenticationService;
        #endregion

        #region Public properties
        [ObservableProperty]
        private ApplicationState _applicationState;
        public ThemeViewModel ThemeViewModel { get; }
        public LocalizationViewModel LocalizationViewModel { get; }
        public NavigationViewModel NavigationViewModel { get; }
        public bool IsLoggedIn => ApplicationState.IsLoggedIn;
        public string UserNameDisplay => ApplicationState.CurrentUser?.FullName ?? "Guest";
        public bool ShowUserName => ApplicationBuildInfo.AuthenticationEnabled && ApplicationState.IsAuthenticationRequired && ApplicationState.IsLoggedIn;
        public bool ShowLoginButton => ApplicationBuildInfo.AuthenticationEnabled && ApplicationState.IsAuthenticationRequired && !ApplicationState.IsLoggedIn;
        public bool ShowLogoutButton => ApplicationBuildInfo.AuthenticationEnabled && ApplicationState.IsAuthenticationRequired && ApplicationState.IsLoggedIn;
        public static string ApplicationVersion => ApplicationBuildInfo.Version;
        #endregion

        // Constructor
        public MainViewModel(
            ILocalizationService localization,
            ThemeViewModel theme,
            NavigationViewModel navigationViewModel,
            ILogger<MainViewModel> logger,
            LocalizationViewModel localizationViewModel,
            INavigationService navigationService,
            IAuthenticationService authenticationService,
            ApplicationState applicationState)
        : base(localization)
        {
            _logger = logger;
            _navigationService = navigationService;
            _authenticationService = authenticationService;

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
            bool isLoginSuccessful = await _authenticationService.ShowLoginAsync();

            if (isLoginSuccessful)
            {
                await _navigationService.NavigateAsync("dashboard");
            }
        }

        /// <summary>
        /// Log out the current user.
        /// </summary>
        [RelayCommand]
        private async Task LogoutAsync()
        {
            _logger.LogDebug("User {UserId} logged out.", ApplicationState.CurrentUser?.UserName);
            ApplicationState.Logout();
            await _navigationService.ClearAsync();
            await LoginAsync();
        }
        #endregion
    }
}