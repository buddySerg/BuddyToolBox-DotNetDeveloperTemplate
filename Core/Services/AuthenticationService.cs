using BTB.Core.Base;
using BTB.Core.Dialogs;
using BTB.Core.Localization;
using BTB.Features.Users;

namespace BTB.Core.Services;

/// <summary>
/// User authentication by determining whether login is required and displaying the login dialog when necessary.
/// </summary>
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
        UserLoginViewModel userLoginViewModel, ILocalizationService localization) : base(localization)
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
#pragma warning disable CS0162 // Unerreichbarer Code wurde entdeckt.
            return false;
#pragma warning restore CS0162 // Unerreichbarer Code wurde entdeckt.
        }

        return (await _userService.IsLoginRequiredAsync()).Value;
    }

    /// <summary>
    /// Shows the login dialog if authentication is required; otherwise completes without displaying anything. 
    /// </summary>
    public async Task ShowLoginAsync()
    {
        if (!await IsAuthenticationRequiredAsync())
        {
            return;
        }

        await _dialogService.Show(_userLoginViewModel, Translate["Features.Users.Login"],
            new DialogOptions
            {
                PrimaryButtonText = Translate["Features.Users.Login"],
                PrimaryButtonValidation = _userLoginViewModel.ValidateLoginAsync
            });
    }
    #endregion
}