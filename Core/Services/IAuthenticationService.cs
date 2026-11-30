namespace BTB.Core.Services;

/// <summary>
/// User authentication by determining whether login is required and displaying the login dialog when necessary.
/// </summary>

public interface IAuthenticationService
{
    /// <summary>
    /// Determines whether the user must log in.
    /// </summary>
    Task<bool> IsAuthenticationRequiredAsync();

    /// <summary>
    /// Shows the login dialog if authentication is required; otherwise completes without displaying anything. 
    /// </summary>
    Task ShowLoginAsync();
}