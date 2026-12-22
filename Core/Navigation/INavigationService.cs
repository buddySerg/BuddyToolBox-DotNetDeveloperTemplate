namespace BTB.Core.Navigation;

/// <summary>
/// Defines navigation operations for moving between application routes.
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// Indicates whether the navigation service can navigate back.
    /// </summary>
    bool CanGoBack { get; }

    /// <summary>
    /// Navigates to the specified route asynchronously.
    /// </summary>
    Task NavigateAsync(string route);

    /// <summary>
    /// Clears the existing content asynchronously.
    /// </summary>
    Task ClearAsync();

    /// <summary>
    /// Navigates back asynchronously.
    /// </summary>
    Task GoBackAsync();
}