using BTB.Core;
using BTB.Core.Base;
using BTB.Core.Enums;
using BTB.Services.Localization;

using CommunityToolkit.Mvvm.ComponentModel;

namespace BTB.Features.SplashScreen;

public sealed partial class SplashViewModel : LocalizedViewModelBase
{
    #region Public Properties
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    private SplashStatus _status;
    public string StatusText => Translate[$"Splash.{Status.Step}"];

    /// <summary>
    /// Gets the current application state.
    /// </summary>
    public ApplicationState ApplicationState { get; }
    public static string ApplicationVersion => ApplicationBuildInfo.Version;

    #endregion Public Properties

    // Constructor
    public SplashViewModel(ILocalizationService localization, ApplicationState applicationState) : base(localization)
    {
        ApplicationState = applicationState;
        Status = new SplashStatus(StartupStep.StartingServices, 10);
    }

    #region Public Methods
    /// <summary>
    /// Updates the splash status with the current startup step and progress value.
    /// </summary>
    public async Task UpdateStatusAsync(StartupStep step, double progress)
    {
        Status = new SplashStatus(step, progress);
        await Task.Delay(100);
    }
    #endregion
}