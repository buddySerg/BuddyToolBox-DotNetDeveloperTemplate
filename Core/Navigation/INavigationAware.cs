namespace BTB.Core.Navigation;

/// <summary>
/// Defines lifecycle callbacks that are invoked during navigation.
/// </summary>
public interface INavigationAware
{
    /// <summary>
    /// Invoked when navigation enters the current page.
    /// </summary>
    Task OnNavigatedToAsync(RouteContext context);

    /// <summary>
    /// Invoked when navigation leaves the current page.
    /// </summary>
    Task OnNavigatedFromAsync(RouteContext context);
}
