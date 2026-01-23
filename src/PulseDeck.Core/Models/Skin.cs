// ============================================================================
// PulseDeck - Skin Model
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Defines the structure for player skins/themes
// ============================================================================

using System.Text.Json.Serialization;

namespace PulseDeck.Core.Models;

/// <summary>
/// Represents a visual skin/theme for the PulseDeck player.
/// Skins define colors, styles, and visual appearance.
/// </summary>
public class Skin
{
    #region Properties

    /// <summary>
    /// Unique identifier for this skin
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the skin
    /// </summary>
    public string Name { get; set; } = "Default";

    /// <summary>
    /// Author who created this skin
    /// </summary>
    public string Author { get; set; } = "LAZYFROG-KZ";

    /// <summary>
    /// Skin version number
    /// </summary>
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// Optional description of the skin
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Primary background color (hex format)
    /// </summary>
    public string BackgroundColor { get; set; } = "#1E293B";

    /// <summary>
    /// Secondary/container background color
    /// </summary>
    public string ContainerColor { get; set; } = "#0F172A";

    /// <summary>
    /// Display/screen background color
    /// </summary>
    public string DisplayColor { get; set; } = "#000000";

    /// <summary>
    /// Primary text color
    /// </summary>
    public string TextColor { get; set; } = "#06B6D4";

    /// <summary>
    /// Secondary/accent text color
    /// </summary>
    public string AccentColor { get; set; } = "#22D3EE";

    /// <summary>
    /// Button background color
    /// </summary>
    public string ButtonColor { get; set; } = "#334155";

    /// <summary>
    /// Button hover color
    /// </summary>
    public string ButtonHoverColor { get; set; } = "#475569";

    /// <summary>
    /// Button pressed/active color
    /// </summary>
    public string ButtonActiveColor { get; set; } = "#1E293B";

    /// <summary>
    /// Progress bar fill color
    /// </summary>
    public string ProgressColor { get; set; } = "#06B6D4";

    /// <summary>
    /// Seek bar background color
    /// </summary>
    public string SeekBarColor { get; set; } = "#1E293B";

    /// <summary>
    /// Visualizer bar/wave color
    /// </summary>
    public string VisualizerColor { get; set; } = "#06B6D4";

    /// <summary>
    /// Border/bevel highlight color (light edge)
    /// </summary>
    public string BevelLightColor { get; set; } = "#64748B";

    /// <summary>
    /// Border/bevel shadow color (dark edge)
    /// </summary>
    public string BevelDarkColor { get; set; } = "#0F172A";

    /// <summary>
    /// Title bar background color
    /// </summary>
    public string TitleBarColor { get; set; } = "#1E40AF";

    /// <summary>
    /// Title bar text color
    /// </summary>
    public string TitleTextColor { get; set; } = "#FFFFFF";

    /// <summary>
    /// Glow/shadow color for neon effects
    /// </summary>
    public string GlowColor { get; set; } = "#06B6D4";

    /// <summary>
    /// Whether to use beveled (3D) button style
    /// </summary>
    public bool UseBeveledButtons { get; set; } = true;

    /// <summary>
    /// Border radius for containers (0 for sharp corners)
    /// </summary>
    public double BorderRadius { get; set; } = 2;

    /// <summary>
    /// Font family for LED-style display text
    /// </summary>
    public string DisplayFontFamily { get; set; } = "Consolas";

    /// <summary>
    /// Font family for general UI text
    /// </summary>
    public string UiFontFamily { get; set; } = "Segoe UI";

    /// <summary>
    /// Dictionary mapping UI regions to image file paths
    /// </summary>
    [JsonIgnore]
    public Dictionary<string, SkinRegion> ImageMap { get; set; } = new();

    #endregion

    #region Static Presets

    /// <summary>
    /// Gets the default "Pulse Classic" skin
    /// </summary>
    public static Skin PulseClassic => new()
    {
        Id = "pulse-classic",
        Name = "Pulse Classic",
        Author = "LAZYFROG-KZ",
        Description = "The classic PulseDeck look - dark slate with cyan accents",
        BackgroundColor = "#1E293B",
        ContainerColor = "#0F172A",
        DisplayColor = "#000000",
        TextColor = "#06B6D4",
        AccentColor = "#22D3EE",
        ButtonColor = "#334155",
        ButtonHoverColor = "#475569",
        ButtonActiveColor = "#1E293B",
        ProgressColor = "#06B6D4",
        SeekBarColor = "#1E293B",
        VisualizerColor = "#06B6D4",
        BevelLightColor = "#64748B",
        BevelDarkColor = "#0F172A",
        TitleBarColor = "#1E40AF",
        TitleTextColor = "#FFFFFF",
        GlowColor = "#06B6D4",
        UseBeveledButtons = true,
        BorderRadius = 2
    };

    /// <summary>
    /// Gets the "Neon Night" skin with purple accents
    /// </summary>
    public static Skin NeonNight => new()
    {
        Id = "neon-night",
        Name = "Neon Night",
        Author = "LAZYFROG-KZ",
        Description = "Cyberpunk-inspired dark theme with neon purple glow",
        BackgroundColor = "#000000",
        ContainerColor = "#18181B",
        DisplayColor = "#18181B",
        TextColor = "#A855F7",
        AccentColor = "#C084FC",
        ButtonColor = "#18181B",
        ButtonHoverColor = "#27272A",
        ButtonActiveColor = "#3F3F46",
        ProgressColor = "#A855F7",
        SeekBarColor = "#09090B",
        VisualizerColor = "#A855F7",
        BevelLightColor = "#A855F7",
        BevelDarkColor = "#000000",
        TitleBarColor = "#18181B",
        TitleTextColor = "#A855F7",
        GlowColor = "#A855F7",
        UseBeveledButtons = false,
        BorderRadius = 8
    };

    /// <summary>
    /// Gets the "Windows 95" retro skin
    /// </summary>
    public static Skin Windows95 => new()
    {
        Id = "win95",
        Name = "Windows 95",
        Author = "LAZYFROG-KZ",
        Description = "Classic Windows 95 visual style with 3D beveled controls",
        BackgroundColor = "#C0C0C0",
        ContainerColor = "#C0C0C0",
        DisplayColor = "#FFFFFF",
        TextColor = "#000000",
        AccentColor = "#000000",
        ButtonColor = "#C0C0C0",
        ButtonHoverColor = "#D0D0D0",
        ButtonActiveColor = "#A0A0A0",
        ProgressColor = "#000080",
        SeekBarColor = "#C0C0C0",
        VisualizerColor = "#000080",
        BevelLightColor = "#FFFFFF",
        BevelDarkColor = "#808080",
        TitleBarColor = "#000080",
        TitleTextColor = "#FFFFFF",
        GlowColor = "#000080",
        UseBeveledButtons = true,
        BorderRadius = 0,
        DisplayFontFamily = "MS Sans Serif",
        UiFontFamily = "MS Sans Serif"
    };

    /// <summary>
    /// Gets the "CyberDeck" hacker-style skin
    /// </summary>
    public static Skin CyberDeck => new()
    {
        Id = "cyberdeck",
        Name = "Cyber Deck",
        Author = "LAZYFROG-KZ",
        Description = "Matrix-inspired green-on-black terminal aesthetic",
        BackgroundColor = "#050505",
        ContainerColor = "#001500",
        DisplayColor = "#001500",
        TextColor = "#00FF41",
        AccentColor = "#00FF41",
        ButtonColor = "#000000",
        ButtonHoverColor = "#002200",
        ButtonActiveColor = "#003300",
        ProgressColor = "#00FF41",
        SeekBarColor = "#001500",
        VisualizerColor = "#00FF41",
        BevelLightColor = "#00FF41",
        BevelDarkColor = "#001500",
        TitleBarColor = "#001500",
        TitleTextColor = "#00FF41",
        GlowColor = "#00FF41",
        UseBeveledButtons = false,
        BorderRadius = 0,
        DisplayFontFamily = "Consolas"
    };

    /// <summary>
    /// Gets all available preset skins
    /// </summary>
    public static IReadOnlyList<Skin> AllPresets => new List<Skin>
    {
        PulseClassic,
        NeonNight,
        Windows95,
        CyberDeck
    };

    #endregion

    #region Methods

    /// <summary>
    /// Returns string representation of the skin
    /// </summary>
    public override string ToString()
    {
        return $"[Skin] {Name} by {Author}";
    }

    #endregion
}

/// <summary>
/// Defines a region within a skin's image assets
/// </summary>
public class SkinRegion
{
    /// <summary>
    /// X coordinate of the region
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// Y coordinate of the region
    /// </summary>
    public int Y { get; set; }

    /// <summary>
    /// Width of the region
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// Height of the region
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// Optional path to the image file
    /// </summary>
    public string? ImagePath { get; set; }
}
