using BTB.Core;
using BTB.Core.Base;
using BTB.Features.Users;
using BTB.Services.Dialogs;
using BTB.Services.Localization;

using Wpf.Ui.Controls;

namespace BTB.Services.Authentication;

/// <summary>
/// Provides authentication workflow coordination, including login requirement checks and login dialog handling.
/// </summary>
/// <remarks>Uses localized login prompts and validates login input through the configured dialog primary-button validation.</remarks>
public class AuthenticationService : LocalizedViewModelBase, IAuthenticationService
{
    #region Private Fields
    private readonly IUserService _userService;
    private readonly IDialogService _dialogService;
    private readonly UserLoginViewModel _userLoginViewModel;
    #endregion

    // Constructor
    public AuthenticationService(
        IUserService userService,
        IDialogService dialogService,
        UserLoginViewModel userLoginViewModel,
        ILocalizationService localization) : base(localization)
    {
        _userService = userService;
        _dialogService = dialogService;
        _userLoginViewModel = userLoginViewModel;
    }

    #region Public Methods
    /// <summary>
    /// Determines whether the user must log in.
    /// </summary>
    public async Task<bool> IsAuthenticationRequiredAsync()
    {
        if (!ApplicationBuildInfo.AuthenticationEnabled)
        {
            return false;
        }

        return (await _userService.IsLoginRequiredAsync()).Value;
    }

    /// <summary>
    /// Displays the login dialog and waits for the user to complete or cancel login.
    /// </summary>
    /// <remarks>The login remains subject to validation through the configured primary-button validation.</remarks>
    public async Task<bool> ShowLoginAsync()
    {

        ContentDialogResult dialogResult = await _dialogService.Show(_userLoginViewModel, Translate["Features.Users.Login"],
            new DialogOptions
            {
                PrimaryButtonText = Translate["Features.Users.Login"],
                PrimaryButtonValidation = _userLoginViewModel.ValidateLoginAsync
            });

        return dialogResult == ContentDialogResult.Primary;
    }
    #endregion
}