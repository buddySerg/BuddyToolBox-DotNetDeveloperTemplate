using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

using BTB.Core.Enums;

using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace BTB.Services.Theme;

/// <summary>
/// Provides theme management for the application and its WPF UI controls.
/// </summary>
public sealed class ThemeService : IThemeService
{
    #region private Fields
    /// <summary>
    /// Defines the relative path to the application's custom theme resources.
    /// </summary>
    private const string ThemePath = "/Resources/Themes/";
    #endregion

    #region Public Properties
    /// <summary>
    /// Theme currently applied to the application.
    /// </summary>
    public AppTheme CurrentTheme { get; private set; } = AppTheme.Dark;
    #endregion

    #region Public Methods
    /// <summary>
    /// Applies the specified theme to the application, including WPF UI controls and the application's custom resource dictionaries.
    /// </summary>
    public void SetTheme(AppTheme theme)
    {
        CurrentTheme = theme;

        ApplyCustomTheme(theme);

        ApplicationTheme applicationTheme = theme switch
        {
            AppTheme.Dark => ApplicationTheme.Dark,
            AppTheme.Light => ApplicationTheme.Light,
            _ => ApplicationTheme.Dark
        };

        ApplicationThemeManager.Apply(applicationTheme, WindowBackdropType.Mica);

        if (Application.Current.Resources["AccentColor"] is Color accentColor)
        {
            ApplicationAccentColorManager.Apply(accentColor, applicationTheme);
        }
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Applies the specified custom theme by updating the application's merged resource dictionaries.
    /// </summary>
    private static void ApplyCustomTheme(AppTheme theme)
    {
        Collection<ResourceDictionary> dictionaries = Application.Current.Resources.MergedDictionaries;

        ResourceDictionary? oldTheme = dictionaries
            .FirstOrDefault(dictionary => dictionary.Source?.OriginalString.Contains("/Resources/Themes/Theme.", StringComparison.OrdinalIgnoreCase) == true
            && !dictionary.Source.OriginalString.EndsWith("Theme.Shared.xaml", StringComparison.OrdinalIgnoreCase));

        if (oldTheme is not null)
        {
            dictionaries.Remove(oldTheme);
        }

        dictionaries.Add(new ResourceDictionary
        {
            Source = new Uri($"{ThemePath}Theme.{theme}.xaml", UriKind.Relative)
        });
    }
    #endregion
}
