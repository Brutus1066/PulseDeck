// ============================================================================
// PulseDeck - Theme Service Interface
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Interface for managing UI themes/skins
// ============================================================================

namespace PulseDeck.Core.Services;

/// <summary>
/// Interface for theme/skin management
/// Provides runtime theme switching capabilities
/// </summary>
public interface IThemeService
{
    #region Properties

    /// <summary>
    /// Currently active theme name
    /// </summary>
    string CurrentThemeName { get; }

    /// <summary>
    /// Available theme names
    /// </summary>
    IReadOnlyList<string> AvailableThemes { get; }

    #endregion

    #region Events

    /// <summary>
    /// Raised when the theme changes
    /// </summary>
    event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

    #endregion

    #region Methods

    /// <summary>
    /// Initializes the theme service and applies the default theme.
    /// Call this after Application startup is complete.
    /// </summary>
    void Initialize();

    /// <summary>
    /// Switches to the specified theme
    /// </summary>
    /// <param name="themeName">Name of the theme to activate</param>
    void SetTheme(string themeName);

    /// <summary>
    /// Cycles to the next available theme
    /// </summary>
    void NextTheme();

    /// <summary>
    /// Cycles to the previous available theme
    /// </summary>
    void PreviousTheme();

    #endregion
}

/// <summary>
/// Event args for theme changes
/// </summary>
public class ThemeChangedEventArgs : EventArgs
{
    /// <summary>
    /// Previous theme name
    /// </summary>
    public string OldThemeName { get; init; } = string.Empty;

    /// <summary>
    /// New theme name
    /// </summary>
    public string NewThemeName { get; init; } = string.Empty;
}
