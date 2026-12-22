namespace BTB.Services.Authentication;

/// <summary>
/// Provides operations for determining authentication requirements and displaying user login.
/// </summary>

public interface IAuthenticationService
{
    /// <summary>
    /// Determines whether the user must log in.
    /// </summary>
    Task<bool> IsAuthenticationRequiredAsync();

    /// <summary>
    /// Displays the login interface asynchronously.    
    /// </summary>
    Task<bool> ShowLoginAsync();
}