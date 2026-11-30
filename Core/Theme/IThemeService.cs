using BTB.Core.Enums;

namespace BTB.Core.Theme;

public interface IThemeService
{
    /// <summary>
    /// Current theme of the application.
    /// </summary>
    AppTheme CurrentTheme { get; }

    /// <summary>
    /// Sets the theme of the application.
    /// </summary>
    void SetTheme(AppTheme theme);
}