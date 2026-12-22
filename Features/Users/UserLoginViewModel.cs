using BTB.Core;
using BTB.Core.Base;
using BTB.Core.Enums;
using BTB.Core.Results;
using BTB.Data.Entities;
using BTB.Services;
using BTB.Services.Localization;

using CommunityToolkit.Mvvm.ComponentModel;

using Microsoft.Extensions.Logging;

namespace BTB.Features.Users;

/// <summary>
/// Coordinates user login, exposes login-related state to the UI, and updates the application state after successful authentication.
/// </summary>
public partial class UserLoginViewModel : LocalizedViewModelBase
{

    #region private Fields
    private readonly ILogger<UserLoginViewModel> _logger;
    private readonly IUserService _userService;
    private readonly ApplicationState _applicationState;
    #endregion

    #region Public Properties
    [ObservableProperty]
    private string _userName = string.Empty;
    [ObservableProperty]
    private string _userPassword = string.Empty;
    [ObservableProperty]
    private string _loginMessage = string.Empty;
    #endregion

    // Constructor
    public UserLoginViewModel(ILocalizationService localization, IUserService userService, ILogger<UserLoginViewModel> logger, ApplicationState applicationState) : base(localization)
    {
        _userService = userService;
        _logger = logger;
        _applicationState = applicationState;
    }

    #region Public Methods
    /// <summary>
    /// Validates the login
    /// </summary>
    public async Task<bool> ValidateLoginAsync()
    {
        LoginMessage = string.Empty;

        Result<User> loginResult = await _userService.LoginAsync(UserName, UserPassword);

        if (loginResult.Status == ResultStatus.Unauthorized)
        {
            LoginMessage = loginResult.Message ?? "";
            return false;
        }

        if (loginResult.IsSuccess)
        {
            _applicationState.SetCurrentUser(loginResult.Value);
            _logger.LogDebug("User {UserName} logged in successfully.", UserName);
            return true;
        }
        else
        {
            LoginMessage = loginResult.Message ?? "";
            return false;
        }
    }
    #endregion
}