// ============================================================================
// PulseDeck - Theme Manifest Model
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: JSON theme manifest data model for the new plugin-style theme system
// ============================================================================

using System.Text.Json.Serialization;

namespace PulseDeck.UI.Themes;

/// <summary>
/// Root theme manifest model - maps to manifest.json
/// </summary>
public class ThemeManifest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("author")]
    public string Author { get; set; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("format_version")]
    public string FormatVersion { get; set; } = "1.0";

    [JsonPropertyName("preview")]
    public string Preview { get; set; } = "preview.png";

    [JsonPropertyName("palette")]
    public ThemePalette Palette { get; set; } = new();

    [JsonPropertyName("fonts")]
    public ThemeFonts Fonts { get; set; } = new();

    [JsonPropertyName("effects")]
    public ThemeEffects Effects { get; set; } = new();

    [JsonPropertyName("assets")]
    public ThemeAssets Assets { get; set; } = new();

    [JsonPropertyName("compatibility")]
    public List<string> Compatibility { get; set; } = new();
}

/// <summary>
/// Color palette definitions
/// </summary>
public class ThemePalette
{
    [JsonPropertyName("frame")]
    public FrameColors Frame { get; set; } = new();

    [JsonPropertyName("bevel")]
    public BevelColors Bevel { get; set; } = new();

    [JsonPropertyName("led")]
    public LedColors Led { get; set; } = new();

    [JsonPropertyName("spectrum")]
    public SpectrumColors Spectrum { get; set; } = new();

    [JsonPropertyName("button")]
    public ButtonColors Button { get; set; } = new();

    [JsonPropertyName("titleBar")]
    public TitleBarColors TitleBar { get; set; } = new();

    [JsonPropertyName("playlist")]
    public PlaylistColors Playlist { get; set; } = new();

    [JsonPropertyName("slider")]
    public SliderColors Slider { get; set; } = new();
}

public class FrameColors
{
    [JsonPropertyName("dark")]
    public string Dark { get; set; } = "#1A1A1A";

    [JsonPropertyName("mid")]
    public string Mid { get; set; } = "#2A2A2A";

    [JsonPropertyName("light")]
    public string Light { get; set; } = "#3D3D3D";

    [JsonPropertyName("highlight")]
    public string Highlight { get; set; } = "#4A4A4A";
}

public class BevelColors
{
    [JsonPropertyName("light")]
    public string Light { get; set; } = "#5A5A5A";

    [JsonPropertyName("dark")]
    public string Dark { get; set; } = "#0A0A0A";
}

public class LedColors
{
    [JsonPropertyName("background")]
    public string Background { get; set; } = "#0A1408";

    [JsonPropertyName("text")]
    public string Text { get; set; } = "#00FF41";

    [JsonPropertyName("textDim")]
    public string TextDim { get; set; } = "#004D13";

    [JsonPropertyName("accent")]
    public string Accent { get; set; } = "#00FF41";

    [JsonPropertyName("glow")]
    public string Glow { get; set; } = "#00FF00";
}

public class SpectrumColors
{
    [JsonPropertyName("low")]
    public string Low { get; set; } = "#00FF00";

    [JsonPropertyName("mid")]
    public string Mid { get; set; } = "#FFFF00";

    [JsonPropertyName("high")]
    public string High { get; set; } = "#FF6600";

    [JsonPropertyName("peak")]
    public string Peak { get; set; } = "#FF0000";
}

public class ButtonColors
{
    [JsonPropertyName("face")]
    public string Face { get; set; } = "#3A3A3A";

    [JsonPropertyName("hover")]
    public string Hover { get; set; } = "#4A4A4A";

    [JsonPropertyName("pressed")]
    public string Pressed { get; set; } = "#2A2A2A";
}

public class TitleBarColors
{
    [JsonPropertyName("start")]
    public string Start { get; set; } = "#0A1F3A";

    [JsonPropertyName("mid")]
    public string Mid { get; set; } = "#0A2D4A";

    [JsonPropertyName("end")]
    public string End { get; set; } = "#0A1F3A";

    [JsonPropertyName("text")]
    public string Text { get; set; } = "#FFFFFF";
}

public class PlaylistColors
{
    [JsonPropertyName("background")]
    public string Background { get; set; } = "#0A0A0A";

    [JsonPropertyName("text")]
    public string Text { get; set; } = "#00FF41";

    [JsonPropertyName("selected")]
    public string Selected { get; set; } = "#1A3A1A";

    [JsonPropertyName("hover")]
    public string Hover { get; set; } = "#0D1F0D";
}

public class SliderColors
{
    [JsonPropertyName("track")]
    public string Track { get; set; } = "#1A1A1A";

    [JsonPropertyName("thumb")]
    public string Thumb { get; set; } = "#4A4A4A";
}

/// <summary>
/// Font definitions
/// </summary>
public class ThemeFonts
{
    [JsonPropertyName("main")]
    public FontSpec Main { get; set; } = new();

    [JsonPropertyName("display")]
    public FontSpec Display { get; set; } = new();

    [JsonPropertyName("labels")]
    public FontSpec Labels { get; set; } = new();
}

public class FontSpec
{
    [JsonPropertyName("family")]
    public string Family { get; set; } = "Consolas";

    [JsonPropertyName("weight")]
    public string Weight { get; set; } = "Bold";
}

/// <summary>
/// Visual effects like glows
/// </summary>
public class ThemeEffects
{
    [JsonPropertyName("ledGlow")]
    public GlowEffect LedGlow { get; set; } = new();
}

public class GlowEffect
{
    [JsonPropertyName("color")]
    public string Color { get; set; } = "#00FF00";

    [JsonPropertyName("blurRadius")]
    public double BlurRadius { get; set; } = 8;

    [JsonPropertyName("opacity")]
    public double Opacity { get; set; } = 0.7;
}

/// <summary>
/// Asset paths relative to theme folder
/// </summary>
public class ThemeAssets
{
    [JsonPropertyName("playButton")]
    public string PlayButton { get; set; } = "brushes/play.png";

    [JsonPropertyName("pauseButton")]
    public string PauseButton { get; set; } = "brushes/pause.png";

    [JsonPropertyName("stopButton")]
    public string StopButton { get; set; } = "brushes/stop.png";

    [JsonPropertyName("eqBackground")]
    public string EqBackground { get; set; } = "brushes/eq-bg.png";

    [JsonPropertyName("bevelStyle")]
    public string BevelStyle { get; set; } = "classic";
}
