// ============================================================================
// PulseDeck - Seek Slider Control
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Custom slider with retro styling for seek/volume control
// ============================================================================

using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace PulseDeck.UI.Controls;

/// <summary>
/// A custom slider control with a retro appearance.
/// Used for seek bar and volume control.
/// </summary>
public class RetroSlider : Slider
{
    #region Dependency Properties

    /// <summary>
    /// Color of the progress fill
    /// </summary>
    public static readonly DependencyProperty ProgressColorProperty =
        DependencyProperty.Register(
            nameof(ProgressColor),
            typeof(Brush),
            typeof(RetroSlider),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(6, 182, 212))));

    /// <summary>
    /// Color of the track background
    /// </summary>
    public static readonly DependencyProperty TrackColorProperty =
        DependencyProperty.Register(
            nameof(TrackColor),
            typeof(Brush),
            typeof(RetroSlider),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(30, 41, 59))));

    /// <summary>
    /// Color of the thumb
    /// </summary>
    public static readonly DependencyProperty ThumbColorProperty =
        DependencyProperty.Register(
            nameof(ThumbColor),
            typeof(Brush),
            typeof(RetroSlider),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(100, 116, 139))));

    /// <summary>
    /// Height of the track
    /// </summary>
    public static readonly DependencyProperty TrackHeightProperty =
        DependencyProperty.Register(
            nameof(TrackHeight),
            typeof(double),
            typeof(RetroSlider),
            new PropertyMetadata(6.0));

    /// <summary>
    /// Width of the thumb
    /// </summary>
    public static readonly DependencyProperty ThumbWidthProperty =
        DependencyProperty.Register(
            nameof(ThumbWidth),
            typeof(double),
            typeof(RetroSlider),
            new PropertyMetadata(12.0));

    /// <summary>
    /// Height of the thumb
    /// </summary>
    public static readonly DependencyProperty ThumbHeightProperty =
        DependencyProperty.Register(
            nameof(ThumbHeight),
            typeof(double),
            typeof(RetroSlider),
            new PropertyMetadata(16.0));

    /// <summary>
    /// Whether the slider is being dragged
    /// </summary>
    public static readonly DependencyProperty IsDraggingProperty =
        DependencyProperty.Register(
            nameof(IsDragging),
            typeof(bool),
            typeof(RetroSlider),
            new PropertyMetadata(false));

    /// <summary>
    /// Whether to show glow effect on progress
    /// </summary>
    public static readonly DependencyProperty ShowGlowProperty =
        DependencyProperty.Register(
            nameof(ShowGlow),
            typeof(bool),
            typeof(RetroSlider),
            new PropertyMetadata(true));

    #endregion

    #region Properties

    public Brush ProgressColor
    {
        get => (Brush)GetValue(ProgressColorProperty);
        set => SetValue(ProgressColorProperty, value);
    }

    public Brush TrackColor
    {
        get => (Brush)GetValue(TrackColorProperty);
        set => SetValue(TrackColorProperty, value);
    }

    public Brush ThumbColor
    {
        get => (Brush)GetValue(ThumbColorProperty);
        set => SetValue(ThumbColorProperty, value);
    }

    public double TrackHeight
    {
        get => (double)GetValue(TrackHeightProperty);
        set => SetValue(TrackHeightProperty, value);
    }

    public double ThumbWidth
    {
        get => (double)GetValue(ThumbWidthProperty);
        set => SetValue(ThumbWidthProperty, value);
    }

    public double ThumbHeight
    {
        get => (double)GetValue(ThumbHeightProperty);
        set => SetValue(ThumbHeightProperty, value);
    }

    public bool IsDragging
    {
        get => (bool)GetValue(IsDraggingProperty);
        set => SetValue(IsDraggingProperty, value);
    }

    public bool ShowGlow
    {
        get => (bool)GetValue(ShowGlowProperty);
        set => SetValue(ShowGlowProperty, value);
    }

    #endregion

    #region Events

    /// <summary>
    /// Raised when the user starts dragging the slider
    /// </summary>
    public event EventHandler? DragStarted;

    /// <summary>
    /// Raised when the user stops dragging the slider
    /// </summary>
    public event EventHandler? DragCompleted;

    /// <summary>
    /// Raised when seeking to a new position
    /// </summary>
    public event EventHandler<double>? SeekRequested;

    #endregion

    #region Constructor

    /// <summary>
    /// Static constructor to set default style key
    /// </summary>
    static RetroSlider()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(RetroSlider),
            new FrameworkPropertyMetadata(typeof(RetroSlider)));
    }

    /// <summary>
    /// Creates a new RetroSlider instance
    /// </summary>
    public RetroSlider()
    {
        // Set defaults
        Minimum = 0;
        Maximum = 100;
        Value = 0;

        // DEBUG: Log creation
        Debug.WriteLine("[RetroSlider] Slider created");
    }

    #endregion

    #region Overrides

    /// <summary>
    /// Applies the template and hooks up events
    /// </summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Find the thumb and hook up drag events
        if (GetTemplateChild("PART_Track") is Track track && track.Thumb != null)
        {
            track.Thumb.DragStarted += OnThumbDragStarted;
            track.Thumb.DragCompleted += OnThumbDragCompleted;
        }
    }

    /// <summary>
    /// Handles mouse down to allow clicking anywhere on track
    /// </summary>
    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseLeftButtonDown(e);

        // Calculate position from click
        if (e.Source is not Thumb)
        {
            var position = e.GetPosition(this);
            var percentage = position.X / ActualWidth;
            var newValue = Minimum + (Maximum - Minimum) * percentage;
            newValue = Math.Clamp(newValue, Minimum, Maximum);

            Value = newValue;
            SeekRequested?.Invoke(this, newValue);

            Debug.WriteLine($"[RetroSlider] Click seek to: {newValue:F2}");
        }
    }

    #endregion

    #region Private Methods

    private void OnThumbDragStarted(object sender, DragStartedEventArgs e)
    {
        IsDragging = true;
        DragStarted?.Invoke(this, EventArgs.Empty);
        Debug.WriteLine("[RetroSlider] Drag started");
    }

    private void OnThumbDragCompleted(object sender, DragCompletedEventArgs e)
    {
        IsDragging = false;
        DragCompleted?.Invoke(this, EventArgs.Empty);
        SeekRequested?.Invoke(this, Value);
        Debug.WriteLine($"[RetroSlider] Drag completed at: {Value:F2}");
    }

    #endregion
}
