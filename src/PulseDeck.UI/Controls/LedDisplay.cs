// ============================================================================
// PulseDeck - LED Display Control
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Retro LED/LCD style text display with glow effect
// ============================================================================

using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace PulseDeck.UI.Controls;

/// <summary>
/// A custom control that displays text with a retro LED/LCD appearance.
/// Features a glow effect and optional scrolling marquee for long text.
/// </summary>
public class LedDisplay : Control
{
    #region Dependency Properties

    /// <summary>
    /// The text to display
    /// </summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(
            nameof(Text),
            typeof(string),
            typeof(LedDisplay),
            new PropertyMetadata("PulseDeck", OnTextChanged));

    /// <summary>
    /// The LED/text color
    /// </summary>
    public static readonly DependencyProperty LedColorProperty =
        DependencyProperty.Register(
            nameof(LedColor),
            typeof(Color),
            typeof(LedDisplay),
            new PropertyMetadata(Color.FromRgb(6, 182, 212)));

    /// <summary>
    /// The background/off color
    /// </summary>
    public static readonly DependencyProperty BackgroundColorProperty =
        DependencyProperty.Register(
            nameof(LedBackgroundColor),
            typeof(Color),
            typeof(LedDisplay),
            new PropertyMetadata(Colors.Black));

    /// <summary>
    /// The glow intensity (0-1)
    /// </summary>
    public static readonly DependencyProperty GlowIntensityProperty =
        DependencyProperty.Register(
            nameof(GlowIntensity),
            typeof(double),
            typeof(LedDisplay),
            new PropertyMetadata(0.5));

    /// <summary>
    /// Whether to enable scrolling marquee for long text
    /// </summary>
    public static readonly DependencyProperty EnableMarqueeProperty =
        DependencyProperty.Register(
            nameof(EnableMarquee),
            typeof(bool),
            typeof(LedDisplay),
            new PropertyMetadata(true));

    /// <summary>
    /// Font family for the LED display
    /// </summary>
    public static readonly DependencyProperty LedFontFamilyProperty =
        DependencyProperty.Register(
            nameof(LedFontFamily),
            typeof(FontFamily),
            typeof(LedDisplay),
            new PropertyMetadata(new FontFamily("Consolas")));

    /// <summary>
    /// Font size for the LED display
    /// </summary>
    public static readonly DependencyProperty LedFontSizeProperty =
        DependencyProperty.Register(
            nameof(LedFontSize),
            typeof(double),
            typeof(LedDisplay),
            new PropertyMetadata(14.0));

    #endregion

    #region Properties

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public Color LedColor
    {
        get => (Color)GetValue(LedColorProperty);
        set => SetValue(LedColorProperty, value);
    }

    public Color LedBackgroundColor
    {
        get => (Color)GetValue(BackgroundColorProperty);
        set => SetValue(BackgroundColorProperty, value);
    }

    public double GlowIntensity
    {
        get => (double)GetValue(GlowIntensityProperty);
        set => SetValue(GlowIntensityProperty, value);
    }

    public bool EnableMarquee
    {
        get => (bool)GetValue(EnableMarqueeProperty);
        set => SetValue(EnableMarqueeProperty, value);
    }

    public FontFamily LedFontFamily
    {
        get => (FontFamily)GetValue(LedFontFamilyProperty);
        set => SetValue(LedFontFamilyProperty, value);
    }

    public double LedFontSize
    {
        get => (double)GetValue(LedFontSizeProperty);
        set => SetValue(LedFontSizeProperty, value);
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Static constructor to set default style key
    /// </summary>
    static LedDisplay()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(LedDisplay),
            new FrameworkPropertyMetadata(typeof(LedDisplay)));
    }

    /// <summary>
    /// Creates a new LedDisplay instance
    /// </summary>
    public LedDisplay()
    {
        // Apply glow effect
        Effect = new DropShadowEffect
        {
            Color = LedColor,
            BlurRadius = 10,
            ShadowDepth = 0,
            Opacity = GlowIntensity
        };

        // DEBUG: Log creation
        Debug.WriteLine("[LedDisplay] Display created");
    }

    #endregion

    #region Private Methods

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        Debug.WriteLine($"[LedDisplay] Text changed: {e.NewValue}");
    }

    #endregion
}
