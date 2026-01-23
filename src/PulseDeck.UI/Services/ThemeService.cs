// ============================================================================
// PulseDeck - Theme Service Implementation
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Runtime theme/skin switching for WPF using JSON-based themes
// ============================================================================

using System.Diagnostics;
using System.Windows;
using Microsoft.Extensions.Logging;
using PulseDeck.Core.Services;
using PulseDeck.UI.Themes;

namespace PulseDeck.UI.Services;

/// <summary>
/// Manages UI theme/skin switching at runtime.
/// Now uses JSON-based theme manifests for community-friendly theme creation.
/// Supports WinAmp Classic, Neon Glow, Dark Modern, and custom user themes.
/// </summary>
public class ThemeService : IThemeService
{
    #region Fields

    private readonly ILogger<ThemeService> _logger;
    private readonly ThemeLoader _themeLoader;
    private string _currentThemeName = "WinAmp Classic";

    #endregion

    #region Properties

    /// <inheritdoc/>
    public string CurrentThemeName => _currentThemeName;

    /// <inheritdoc/>
    public IReadOnlyList<string> AvailableThemes => _themeLoader.AvailableThemes;

    /// <summary>
    /// Access to the underlying theme loader for advanced operations
    /// </summary>
    public ThemeLoader ThemeLoader => _themeLoader;

    #endregion

    #region Events

    /// <inheritdoc/>
    public event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new ThemeService instance with JSON-based theme loading
    /// </summary>
    /// <param name="logger">Logger for diagnostics</param>
    public ThemeService(ILogger<ThemeService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        // Initialize JSON theme loader
        _themeLoader = new ThemeLoader();
        
        // Subscribe to theme loader events
        _themeLoader.ThemeChanged += OnThemeLoaderChanged;

        var themeCount = _themeLoader.AvailableThemes.Count;
        Debug.WriteLine($"[ThemeService] Initialized with {themeCount} JSON themes");
        _logger.LogInformation("ThemeService initialized with {Count} JSON themes", themeCount);

        // NOTE: Don't apply theme in constructor - Application.Resources may not be ready
        // Theme will be applied lazily on first access or when Initialize() is called
    }

    /// <summary>
    /// Initialize the theme service and apply the default theme.
    /// Call this after Application startup is complete.
    /// </summary>
    public void Initialize()
    {
        if (_themeLoader.AvailableThemes.Count > 0)
        {
            var defaultTheme = _themeLoader.AvailableThemes.FirstOrDefault() ?? "WinAmp Classic";
            Debug.WriteLine($"[ThemeService] Initializing with default theme: {defaultTheme}");
            SetTheme(defaultTheme);
        }
        else
        {
            Debug.WriteLine("[ThemeService] WARNING: No themes available");
            _logger.LogWarning("No themes available during initialization");
        }
    }

    #endregion

    #region Public Methods

    /// <inheritdoc/>
    public void SetTheme(string themeName)
    {
        if (string.IsNullOrWhiteSpace(themeName))
        {
            Debug.WriteLine("[ThemeService] ERROR: Empty theme name");
            return;
        }

        if (_currentThemeName == themeName)
        {
            Debug.WriteLine($"[ThemeService] Theme already active: {themeName}");
            return;
        }

        try
        {
            var oldTheme = _currentThemeName;

            // Apply theme via JSON loader
            var success = _themeLoader.ApplyThemeByName(themeName);

            if (success)
            {
                _currentThemeName = themeName;
                
                Debug.WriteLine($"[ThemeService] Applied JSON theme: {themeName}");
                _logger.LogInformation("Theme changed from {OldTheme} to {NewTheme}", oldTheme, themeName);

                // Raise event
                ThemeChanged?.Invoke(this, new ThemeChangedEventArgs
                {
                    OldThemeName = oldTheme,
                    NewThemeName = themeName
                });
            }
            else
            {
                Debug.WriteLine($"[ThemeService] Failed to apply theme: {themeName}");
                _logger.LogWarning("Failed to apply theme: {ThemeName}", themeName);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[ThemeService] ERROR applying theme: {ex.Message}");
            _logger.LogError(ex, "Failed to apply theme: {ThemeName}", themeName);
        }
    }

    /// <inheritdoc/>
    public void NextTheme()
    {
        var themes = AvailableThemes.ToList();
        if (themes.Count == 0) return;
        
        var currentIndex = themes.IndexOf(_currentThemeName);
        var nextIndex = (currentIndex + 1) % themes.Count;
        SetTheme(themes[nextIndex]);
    }

    /// <inheritdoc/>
    public void PreviousTheme()
    {
        var themes = AvailableThemes.ToList();
        if (themes.Count == 0) return;
        
        var currentIndex = themes.IndexOf(_currentThemeName);
        var prevIndex = (currentIndex - 1 + themes.Count) % themes.Count;
        SetTheme(themes[prevIndex]);
    }

    /// <summary>
    /// Refresh available themes by re-scanning theme directories
    /// </summary>
    public void RefreshThemes()
    {
        _themeLoader.DiscoverThemes();
        _logger.LogInformation("Refreshed themes, found {Count}", _themeLoader.AvailableThemes.Count);
    }

    /// <summary>
    /// Get detailed info about a theme
    /// </summary>
    public ThemeManifest? GetThemeInfo(string themeName)
    {
        return _themeLoader.GetThemeByName(themeName);
    }

    #endregion

    #region Private Methods

    private void OnThemeLoaderChanged(object? sender, ThemeLoader.ThemeChangedArgs e)
    {
        Debug.WriteLine($"[ThemeService] Theme loader changed: {e.OldThemeId} -> {e.NewThemeId}");
    }

    #endregion
}
