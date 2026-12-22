using BTB.Core.Enums;
using BTB.Core.Settings;
using BTB.Services.Theme;

using CommunityToolkit.Mvvm.ComponentModel;

namespace BTB.Features.Core;

/// <summary>
/// Provides the data and behavior required to select and persist the application theme.
/// </summary>
public partial class ThemeViewModel : ObservableObject
{
    #region Private Fields
    private readonly IThemeService _themeService;
    private readonly IUserSettingsService _userSettingsService;
    #endregion

    #region Public Properties

    /// <summary>
    /// Themes available for selection.
    /// </summary>
    public IReadOnlyList<AppTheme> Themes { get; } = Enum.GetValues<AppTheme>();

    /// <summary>
    /// Currently selected application theme.
    /// </summary>
    [ObservableProperty]
    private AppTheme _selectedTheme;
    #endregion

    // Constructor
    public ThemeViewModel(IThemeService themeService, IUserSettingsService userSettingsService)
    {
        _themeService = themeService;
        _userSettingsService = userSettingsService;

        SelectedTheme = themeService.CurrentTheme;
    }

    #region Events
    /// <summary>
    /// Applies the selected theme and persists the selection to the user settings.
    /// </summary>
    partial void OnSelectedThemeChanged(AppTheme value)
    {
        _themeService.SetTheme(value);
        _ = SaveThemeAsync(value);
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Persists the selected theme to the user settings asynchronously.
    /// </summary>
    private async Task SaveThemeAsync(AppTheme theme)
    {
        await _userSettingsService.UpdateAsync(settings =>
        {
            settings.Theme = theme;
        });
    }
    #endregion
}