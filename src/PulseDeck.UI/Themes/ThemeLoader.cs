// ============================================================================
// PulseDeck - JSON Theme Loader
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Loads JSON-based theme manifests and applies colors to WPF resources
// ============================================================================

using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Microsoft.Extensions.Logging;

namespace PulseDeck.UI.Themes;

/// <summary>
/// Loads theme manifests from JSON and applies them to WPF resources dynamically.
/// Enables community-created themes without recompilation.
/// </summary>
public class ThemeLoader
{
    #region Fields

    private readonly ILogger<ThemeLoader>? _logger;
    private readonly string _themesBasePath;
    private readonly string _userThemesPath;
    private readonly Dictionary<string, ThemeManifest> _loadedThemes = new();
    private string _currentThemeId = "winamp-classic";

    #endregion

    #region Properties

    /// <summary>
    /// Currently active theme ID
    /// </summary>
    public string CurrentThemeId => _currentThemeId;

    /// <summary>
    /// Currently active theme manifest
    /// </summary>
    public ThemeManifest? CurrentTheme => _loadedThemes.GetValueOrDefault(_currentThemeId);

    /// <summary>
    /// List of all available theme names
    /// </summary>
    public IReadOnlyList<string> AvailableThemes => _loadedThemes.Values.Select(t => t.Name).ToList().AsReadOnly();

    /// <summary>
    /// List of all loaded theme manifests
    /// </summary>
    public IReadOnlyDictionary<string, ThemeManifest> LoadedThemes => _loadedThemes.AsReadOnly();

    #endregion

    #region Events

    public event EventHandler<ThemeChangedArgs>? ThemeChanged;

    public class ThemeChangedArgs : EventArgs
    {
        public string OldThemeId { get; set; } = string.Empty;
        public string NewThemeId { get; set; } = string.Empty;
        public ThemeManifest? NewTheme { get; set; }
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new ThemeLoader
    /// </summary>
    public ThemeLoader(ILogger<ThemeLoader>? logger = null)
    {
        _logger = logger;

        // Determine theme paths - look for themes folder relative to app
        var appDir = AppDomain.CurrentDomain.BaseDirectory;

        _themesBasePath = ResolveThemePath(appDir, "themes");
        _userThemesPath = ResolveThemePath(appDir, "user-themes");
        
        Debug.WriteLine($"[ThemeLoader] Themes path: {_themesBasePath}");
        Debug.WriteLine($"[ThemeLoader] User themes path: {_userThemesPath}");

        // Discover and load all themes
        DiscoverThemes();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Discover all available themes in themes and user-themes folders
    /// </summary>
    public void DiscoverThemes()
    {
        _loadedThemes.Clear();

        // Load built-in themes
        if (Directory.Exists(_themesBasePath))
        {
            foreach (var themeDir in Directory.GetDirectories(_themesBasePath))
            {
                LoadThemeFromDirectory(themeDir);
            }
        }

        // Load user themes
        if (Directory.Exists(_userThemesPath))
        {
            foreach (var themeDir in Directory.GetDirectories(_userThemesPath))
            {
                LoadThemeFromDirectory(themeDir);
            }
        }

        Debug.WriteLine($"[ThemeLoader] Discovered {_loadedThemes.Count} themes");
        _logger?.LogInformation("Discovered {Count} themes", _loadedThemes.Count);
    }

    /// <summary>
    /// Load a theme from a directory containing manifest.json
    /// </summary>
    public ThemeManifest? LoadThemeFromDirectory(string themeDir)
    {
        var manifestPath = Path.Combine(themeDir, "manifest.json");
        
        if (!File.Exists(manifestPath))
        {
            Debug.WriteLine($"[ThemeLoader] No manifest.json in {themeDir}");
            return null;
        }

        try
        {
            var json = File.ReadAllText(manifestPath);
            var manifest = JsonSerializer.Deserialize<ThemeManifest>(json);

            if (manifest != null && !string.IsNullOrEmpty(manifest.Id))
            {
                _loadedThemes[manifest.Id] = manifest;
                Debug.WriteLine($"[ThemeLoader] Loaded theme: {manifest.Name} ({manifest.Id})");
                _logger?.LogInformation("Loaded theme: {Name} ({Id})", manifest.Name, manifest.Id);
                return manifest;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[ThemeLoader] Failed to load theme from {themeDir}: {ex.Message}");
            _logger?.LogError(ex, "Failed to load theme from {Path}", themeDir);
        }

        return null;
    }

    /// <summary>
    /// Apply a theme by ID
    /// </summary>
    public bool ApplyTheme(string themeId)
    {
        if (!_loadedThemes.TryGetValue(themeId, out var manifest))
        {
            Debug.WriteLine($"[ThemeLoader] Theme not found: {themeId}");
            _logger?.LogWarning("Theme not found: {ThemeId}", themeId);
            return false;
        }

        return ApplyTheme(manifest);
    }

    /// <summary>
    /// Apply a theme by name (display name)
    /// </summary>
    public bool ApplyThemeByName(string themeName)
    {
        var manifest = _loadedThemes.Values.FirstOrDefault(t => 
            t.Name.Equals(themeName, StringComparison.OrdinalIgnoreCase));
        
        if (manifest == null)
        {
            Debug.WriteLine($"[ThemeLoader] Theme not found by name: {themeName}");
            _logger?.LogWarning("Theme not found by name: {ThemeName}", themeName);
            return false;
        }

        return ApplyTheme(manifest);
    }

    /// <summary>
    /// Apply a theme from its manifest
    /// </summary>
    public bool ApplyTheme(ThemeManifest manifest)
    {
        try
        {
            // Ensure Application.Current is available
            if (Application.Current == null)
            {
                Debug.WriteLine("[ThemeLoader] ERROR: Application.Current is null - theme cannot be applied yet");
                _logger?.LogError("Application.Current is null - theme cannot be applied yet");
                return false;
            }

            var oldThemeId = _currentThemeId;
            
            Debug.WriteLine($"[ThemeLoader] Applying theme: {manifest.Name}");
            _logger?.LogInformation("Applying theme: {Name}", manifest.Name);

            var resources = Application.Current.Resources;

            // Apply all palette colors
            ApplyPaletteColors(resources, manifest.Palette);

            // Apply effects
            ApplyEffects(resources, manifest.Effects);

            // Update current theme
            _currentThemeId = manifest.Id;

            // Raise event
            ThemeChanged?.Invoke(this, new ThemeChangedArgs
            {
                OldThemeId = oldThemeId,
                NewThemeId = manifest.Id,
                NewTheme = manifest
            });

            Debug.WriteLine($"[ThemeLoader] Theme applied successfully: {manifest.Name}");
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[ThemeLoader] Failed to apply theme: {ex.Message}");
            _logger?.LogError(ex, "Failed to apply theme: {Name}", manifest.Name);
            return false;
        }
    }

    /// <summary>
    /// Get theme by name
    /// </summary>
    public ThemeManifest? GetThemeByName(string name)
    {
        return _loadedThemes.Values.FirstOrDefault(t => 
            t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    #endregion

    #region Private Methods

    private static string ResolveThemePath(string appDir, string folderName)
    {
        // 1) Direct child of app directory
        var direct = Path.Combine(appDir, folderName);
        if (Directory.Exists(direct))
        {
            return direct;
        }

        // 2) Walk up parents to handle dev vs. publish layouts
        var current = new DirectoryInfo(appDir);
        for (var depth = 0; depth < 8 && current != null; depth++)
        {
            var candidate = Path.Combine(current.FullName, folderName);
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        // 3) Fallback to direct (even if missing) so logs show expected location
        return direct;
    }

    private void ApplyPaletteColors(ResourceDictionary resources, ThemePalette palette)
    {
        // Frame colors
        SetColorResource(resources, "FrameDarkColor", palette.Frame.Dark);
        SetColorResource(resources, "FrameMidColor", palette.Frame.Mid);
        SetColorResource(resources, "FrameLightColor", palette.Frame.Light);
        SetColorResource(resources, "FrameHighlightColor", palette.Frame.Highlight);

        SetBrushResource(resources, "FrameDarkBrush", palette.Frame.Dark);
        SetBrushResource(resources, "FrameMidBrush", palette.Frame.Mid);
        SetBrushResource(resources, "FrameLightBrush", palette.Frame.Light);

        // Bevel colors
        SetColorResource(resources, "BevelLightColor", palette.Bevel.Light);
        SetColorResource(resources, "BevelDarkColor", palette.Bevel.Dark);
        SetBrushResource(resources, "BevelLightBrush", palette.Bevel.Light);
        SetBrushResource(resources, "BevelDarkBrush", palette.Bevel.Dark);

        // LED colors
        SetColorResource(resources, "LedBackgroundColor", palette.Led.Background);
        SetColorResource(resources, "LedTextColor", palette.Led.Text);
        SetColorResource(resources, "LedTextDimColor", palette.Led.TextDim);
        SetColorResource(resources, "LedAccentColor", palette.Led.Accent);
        SetColorResource(resources, "LedGlowColor", palette.Led.Glow);

        SetBrushResource(resources, "LedBackgroundBrush", palette.Led.Background);
        SetBrushResource(resources, "LedTextBrush", palette.Led.Text);
        SetBrushResource(resources, "LedTextDimBrush", palette.Led.TextDim);
        SetBrushResource(resources, "LedAccentBrush", palette.Led.Accent);

        // Spectrum colors
        SetColorResource(resources, "SpectrumLowColor", palette.Spectrum.Low);
        SetColorResource(resources, "SpectrumMidColor", palette.Spectrum.Mid);
        SetColorResource(resources, "SpectrumHighColor", palette.Spectrum.High);
        SetColorResource(resources, "SpectrumPeakColor", palette.Spectrum.Peak);

        // Button colors
        SetColorResource(resources, "ButtonFaceColor", palette.Button.Face);
        SetColorResource(resources, "ButtonHoverColor", palette.Button.Hover);
        SetColorResource(resources, "ButtonPressedColor", palette.Button.Pressed);

        SetBrushResource(resources, "ButtonFaceBrush", palette.Button.Face);
        SetBrushResource(resources, "ButtonHoverBrush", palette.Button.Hover);
        SetBrushResource(resources, "ButtonPressedBrush", palette.Button.Pressed);

        // Title bar colors
        SetColorResource(resources, "TitleBarStartColor", palette.TitleBar.Start);
        SetColorResource(resources, "TitleBarMidColor", palette.TitleBar.Mid);
        SetColorResource(resources, "TitleBarEndColor", palette.TitleBar.End);
        SetColorResource(resources, "TitleTextColor", palette.TitleBar.Text);
        SetBrushResource(resources, "TitleTextBrush", palette.TitleBar.Text);

        // Title bar gradient
        SetTitleBarGradient(resources, palette.TitleBar);

        // Metallic frame gradient
        SetMetallicFrameGradient(resources, palette.Frame);

        // Playlist colors
        SetColorResource(resources, "PlaylistBgColor", palette.Playlist.Background);
        SetColorResource(resources, "PlaylistTextColor", palette.Playlist.Text);
        SetColorResource(resources, "PlaylistSelectedColor", palette.Playlist.Selected);
        SetColorResource(resources, "PlaylistHoverColor", palette.Playlist.Hover);

        SetBrushResource(resources, "PlaylistBgBrush", palette.Playlist.Background);
        SetBrushResource(resources, "PlaylistTextBrush", palette.Playlist.Text);
        SetBrushResource(resources, "PlaylistSelectedBrush", palette.Playlist.Selected);
        SetBrushResource(resources, "PlaylistHoverBrush", palette.Playlist.Hover);

        // Slider colors
        SetColorResource(resources, "SliderTrackColor", palette.Slider.Track);
        SetColorResource(resources, "SliderThumbColor", palette.Slider.Thumb);
        SetBrushResource(resources, "SliderTrackBrush", palette.Slider.Track);
        SetBrushResource(resources, "SliderThumbBrush", palette.Slider.Thumb);

        // Spectrum gradient
        SetSpectrumGradient(resources, palette.Spectrum);
    }

    private void ApplyEffects(ResourceDictionary resources, ThemeEffects effects)
    {
        // LED glow effect
        var glowColor = ParseColor(effects.LedGlow.Color);
        var glowEffect = new DropShadowEffect
        {
            Color = glowColor,
            BlurRadius = effects.LedGlow.BlurRadius,
            ShadowDepth = 0,
            Opacity = effects.LedGlow.Opacity
        };
        resources["LedGlowEffect"] = glowEffect;
    }

    private void SetColorResource(ResourceDictionary resources, string key, string hexColor)
    {
        var color = ParseColor(hexColor);
        resources[key] = color;
    }

    private void SetBrushResource(ResourceDictionary resources, string key, string hexColor)
    {
        var color = ParseColor(hexColor);
        resources[key] = new SolidColorBrush(color);
    }

    private void SetTitleBarGradient(ResourceDictionary resources, TitleBarColors colors)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 0)
        };
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Start), 0));
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Mid), 0.5));
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.End), 1));
        resources["TitleBarGradient"] = gradient;
    }

    private void SetMetallicFrameGradient(ResourceDictionary resources, FrameColors colors)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Highlight), 0));
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Mid), 0.1));
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Dark), 0.9));
        gradient.GradientStops.Add(new GradientStop(Colors.Black, 1));
        resources["MetallicFrameGradient"] = gradient;
    }

    private void SetSpectrumGradient(ResourceDictionary resources, SpectrumColors colors)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = new Point(0, 1),
            EndPoint = new Point(0, 0)
        };
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Low), 0));
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Mid), 0.6));
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.High), 0.85));
        gradient.GradientStops.Add(new GradientStop(ParseColor(colors.Peak), 1));
        resources["SpectrumGradient"] = gradient;
    }

    private static Color ParseColor(string hexColor)
    {
        try
        {
            return (Color)ColorConverter.ConvertFromString(hexColor);
        }
        catch
        {
            return Colors.Gray;
        }
    }

    #endregion
}
