using BTB.Core.Navigation;

using Microsoft.Extensions.DependencyInjection;

namespace BTB.Features.Navigation;

/// <summary>
/// Navigates between registered routes, manages navigation lifecycle callbacks,
/// and exposes whether the user can return to a previous entry.
/// </summary>
public sealed class NavigationService : INavigationService, IDisposable
{
    #region Private Fields
    private readonly IServiceProvider _serviceProvider;
    private readonly NavigationRegistry _navigationRegistry;
    private readonly NavigationState _navigationState;
    private readonly SemaphoreSlim _navigationLock = new(1, 1);
    #endregion

    #region Public Properties
    public bool CanGoBack => _navigationState.CanGoBack;
    #endregion

    // Constructor
    public NavigationService(IServiceProvider serviceProvider, NavigationRegistry navigationRegistry, NavigationState navigationState)
    {
        _serviceProvider = serviceProvider;
        _navigationRegistry = navigationRegistry;
        _navigationState = navigationState;
    }

    #region Public Methods
    public async Task NavigateAsync(string route)
    {
        await _navigationLock.WaitAsync();

        try
        {
            RouteContext context = _navigationRegistry.Resolve(route);

            if (_navigationState.Current?.Context == context)
            {
                return;
            }

            if (_navigationState.Current?.ViewModel is INavigationAware current)
            {
                await current.OnNavigatedFromAsync(_navigationState.Current.Context);
            }

            object viewModel = _serviceProvider.GetRequiredService(context.ViewModelType!);

            if (viewModel is INavigationAware target)
            {
                await target.OnNavigatedToAsync(context);
            }

            _navigationState.Navigate(new NavigationEntry(context, viewModel));
        }
        finally
        {
            _navigationLock.Release();
        }
    }

    public async Task ClearAsync()
    {
        await _navigationLock.WaitAsync();

        try
        {
            NavigationEntry? current = _navigationState.Current;

            if (current?.ViewModel is INavigationAware aware)
            {
                await aware.OnNavigatedFromAsync(current.Context);
            }

            _navigationState.Clear();
        }
        finally
        {
            _navigationLock.Release();
        }
    }

    public async Task GoBackAsync()
    {
        await _navigationLock.WaitAsync();

        try
        {
            NavigationEntry? current = _navigationState.Current;

            if (current is null || !_navigationState.CanGoBack)
            {
                return;
            }

            if (current.ViewModel is INavigationAware currentAware)
            {
                await currentAware.OnNavigatedFromAsync(current.Context);
            }

            NavigationEntry? previous = _navigationState.GoBack();

            if (previous?.ViewModel is INavigationAware previousAware)
            {
                await previousAware.OnNavigatedToAsync(previous.Context);
            }
        }
        finally
        {
            _navigationLock.Release();
        }
    }

    public void Dispose()
    {
        _navigationLock.Dispose();
    }
    #endregion
}