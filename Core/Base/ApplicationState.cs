using BTB.Core.Enums;
using BTB.Data.Entities;

using CommunityToolkit.Mvvm.ComponentModel;

namespace BTB.Core.Base;

/// <summary>
/// Stores application build information and authentication state, including the current user and their access role.
/// </summary>
public partial class ApplicationState : ObservableObject
{

    #region Public Properties
    /// <summary>
    /// Gets information about the application's build.
    /// </summary>
    public ApplicationBuildInfo Build { get; } = new ApplicationBuildInfo();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLoggedIn))]
    private bool _isAuthenticationRequired;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLoggedIn))]
    [NotifyPropertyChangedFor(nameof(IsAdmin))]
    [NotifyPropertyChangedFor(nameof(IsUser))]
    [NotifyPropertyChangedFor(nameof(IsGuest))]
    private User? _currentUser;

    public bool IsLoggedIn => !Build.AuthenticationEnabled || CurrentUser != null;
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
    public bool IsUser => CurrentUser?.Role == UserRole.User;
    public bool IsGuest => CurrentUser == null || CurrentUser?.Role == UserRole.Guest;
    #endregion

    #region Public Methods
    /// <summary>
    /// Sets the current user and notifies subscribers that the current user has changed.
    /// </summary>
    public void SetCurrentUser(User user)
    {
        CurrentUser = user;
        CurrentUserChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Signs out the current user and notifies subscribers.
    /// </summary>
    public void Logout()
    {
        CurrentUser = null;
        CurrentUserChanged?.Invoke(this, EventArgs.Empty);
    }
    #endregion

    #region Events
    /// <summary>
    /// Occurs when the current user changes.
    /// </summary>
    public event EventHandler? CurrentUserChanged;
    #endregion
}