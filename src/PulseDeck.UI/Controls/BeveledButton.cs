// ============================================================================
// PulseDeck - Beveled Button Control
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Custom WPF button with 3D beveled appearance like WinAmp/Win95
// ============================================================================

using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PulseDeck.UI.Controls;

/// <summary>
/// A custom button control with a 3D beveled appearance.
/// Emulates the classic Windows 95 / WinAmp style buttons.
/// </summary>
public class BeveledButton : Button
{
    #region Dependency Properties

    /// <summary>
    /// The highlight color for the top/left bevel edge
    /// </summary>
    public static readonly DependencyProperty BevelHighlightProperty =
        DependencyProperty.Register(
            nameof(BevelHighlight),
            typeof(Brush),
            typeof(BeveledButton),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(100, 116, 139))));

    /// <summary>
    /// The shadow color for the bottom/right bevel edge
    /// </summary>
    public static readonly DependencyProperty BevelShadowProperty =
        DependencyProperty.Register(
            nameof(BevelShadow),
            typeof(Brush),
            typeof(BeveledButton),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(15, 23, 42))));

    /// <summary>
    /// The thickness of the bevel effect
    /// </summary>
    public static readonly DependencyProperty BevelThicknessProperty =
        DependencyProperty.Register(
            nameof(BevelThickness),
            typeof(double),
            typeof(BeveledButton),
            new PropertyMetadata(2.0));

    /// <summary>
    /// Icon content to display (Unicode/Emoji)
    /// </summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(
            nameof(Icon),
            typeof(string),
            typeof(BeveledButton),
            new PropertyMetadata(null));

    /// <summary>
    /// Whether the button is in pressed state
    /// </summary>
    public static readonly DependencyProperty IsPressedStateProperty =
        DependencyProperty.Register(
            nameof(IsPressedState),
            typeof(bool),
            typeof(BeveledButton),
            new PropertyMetadata(false));

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the highlight brush for the bevel
    /// </summary>
    public Brush BevelHighlight
    {
        get => (Brush)GetValue(BevelHighlightProperty);
        set => SetValue(BevelHighlightProperty, value);
    }

    /// <summary>
    /// Gets or sets the shadow brush for the bevel
    /// </summary>
    public Brush BevelShadow
    {
        get => (Brush)GetValue(BevelShadowProperty);
        set => SetValue(BevelShadowProperty, value);
    }

    /// <summary>
    /// Gets or sets the bevel thickness
    /// </summary>
    public double BevelThickness
    {
        get => (double)GetValue(BevelThicknessProperty);
        set => SetValue(BevelThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon content
    /// </summary>
    public string? Icon
    {
        get => (string?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the button appears pressed
    /// </summary>
    public bool IsPressedState
    {
        get => (bool)GetValue(IsPressedStateProperty);
        set => SetValue(IsPressedStateProperty, value);
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Static constructor to set default style key
    /// </summary>
    static BeveledButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(BeveledButton),
            new FrameworkPropertyMetadata(typeof(BeveledButton)));
    }

    /// <summary>
    /// Creates a new BeveledButton instance
    /// </summary>
    public BeveledButton()
    {
        // DEBUG: Log button creation
        Debug.WriteLine("[BeveledButton] Button created");
    }

    #endregion

    #region Overrides

    /// <summary>
    /// Handles mouse button down to show pressed state
    /// </summary>
    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        IsPressedState = true;
        Debug.WriteLine($"[BeveledButton] Pressed: {Content}");
        base.OnPreviewMouseLeftButtonDown(e);
    }

    /// <summary>
    /// Handles mouse button up to release pressed state
    /// </summary>
    protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        IsPressedState = false;
        Debug.WriteLine($"[BeveledButton] Released: {Content}");
        base.OnPreviewMouseLeftButtonUp(e);
    }

    /// <summary>
    /// Handles mouse leave to release pressed state
    /// </summary>
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        IsPressedState = false;
        base.OnMouseLeave(e);
    }

    #endregion
}
