// ============================================================================
// PulseDeck - Spectrum Visualizer Control
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Real-time audio spectrum analyzer visualization
// ============================================================================

using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace PulseDeck.UI.Controls;

/// <summary>
/// A custom control that visualizes audio frequency spectrum data.
/// Displays as vertical bars representing different frequency bands.
/// NOTE: Inherits from FrameworkElement to properly support DrawingVisual rendering
/// </summary>
public class SpectrumVisualizer : FrameworkElement
{
    #region Constants

    // Default number of bars to display
    private const int DefaultBarCount = 32;

    // Animation smoothing factor (lower = smoother, higher = more responsive)
    private const double SmoothingFactor = 0.3;

    #endregion

    #region Fields

    private readonly DrawingVisual _drawingVisual;
    private readonly VisualCollection _visuals;
    private readonly DispatcherTimer _animationTimer;
    private float[] _currentValues = new float[DefaultBarCount];
    private float[] _targetValues = new float[DefaultBarCount];
    private float[] _peakValues = new float[DefaultBarCount];
    private int[] _peakHoldCounters = new int[DefaultBarCount];

    #endregion

    #region Dependency Properties

    /// <summary>
    /// FFT data to visualize
    /// </summary>
    public static readonly DependencyProperty FftDataProperty =
        DependencyProperty.Register(
            nameof(FftData),
            typeof(float[]),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(null, OnFftDataChanged));

    /// <summary>
    /// Number of bars to display
    /// </summary>
    public static readonly DependencyProperty BarCountProperty =
        DependencyProperty.Register(
            nameof(BarCount),
            typeof(int),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(DefaultBarCount, OnBarCountChanged));

    /// <summary>
    /// Color of the spectrum bars
    /// </summary>
    public static readonly DependencyProperty BarColorProperty =
        DependencyProperty.Register(
            nameof(BarColor),
            typeof(Color),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(Color.FromRgb(6, 182, 212)));

    /// <summary>
    /// Color of peak indicators
    /// </summary>
    public static readonly DependencyProperty PeakColorProperty =
        DependencyProperty.Register(
            nameof(PeakColor),
            typeof(Color),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(Colors.White));

    /// <summary>
    /// Gap between bars in pixels
    /// </summary>
    public static readonly DependencyProperty BarGapProperty =
        DependencyProperty.Register(
            nameof(BarGap),
            typeof(double),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(2.0));

    /// <summary>
    /// Whether to show peak indicators
    /// </summary>
    public static readonly DependencyProperty ShowPeaksProperty =
        DependencyProperty.Register(
            nameof(ShowPeaks),
            typeof(bool),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(true));

    /// <summary>
    /// Whether to use gradient fill for bars
    /// </summary>
    public static readonly DependencyProperty UseGradientProperty =
        DependencyProperty.Register(
            nameof(UseGradient),
            typeof(bool),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(true));

    /// <summary>
    /// Whether the visualizer is animating
    /// </summary>
    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(
            nameof(IsActive),
            typeof(bool),
            typeof(SpectrumVisualizer),
            new PropertyMetadata(true, OnIsActiveChanged));

    #endregion

    #region Properties

    public float[] FftData
    {
        get => (float[])GetValue(FftDataProperty);
        set => SetValue(FftDataProperty, value);
    }

    public int BarCount
    {
        get => (int)GetValue(BarCountProperty);
        set => SetValue(BarCountProperty, value);
    }

    public Color BarColor
    {
        get => (Color)GetValue(BarColorProperty);
        set => SetValue(BarColorProperty, value);
    }

    public Color PeakColor
    {
        get => (Color)GetValue(PeakColorProperty);
        set => SetValue(PeakColorProperty, value);
    }

    public double BarGap
    {
        get => (double)GetValue(BarGapProperty);
        set => SetValue(BarGapProperty, value);
    }

    public bool ShowPeaks
    {
        get => (bool)GetValue(ShowPeaksProperty);
        set => SetValue(ShowPeaksProperty, value);
    }

    public bool UseGradient
    {
        get => (bool)GetValue(UseGradientProperty);
        set => SetValue(UseGradientProperty, value);
    }

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    #endregion

    #region Visual Tree Overrides

    protected override int VisualChildrenCount => _visuals.Count;

    protected override Visual GetVisualChild(int index) => _visuals[index];

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new SpectrumVisualizer instance
    /// </summary>
    public SpectrumVisualizer()
    {
        // Initialize visual collection
        _drawingVisual = new DrawingVisual();
        _visuals = new VisualCollection(this) { _drawingVisual };

        // Initialize arrays
        InitializeArrays(DefaultBarCount);

        // Setup animation timer (60 FPS)
        _animationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        _animationTimer.Tick += OnAnimationTick;
        _animationTimer.Start();

        // DEBUG: Log creation
        Debug.WriteLine("[SpectrumVisualizer] Visualizer created");
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Initializes the data arrays for the specified bar count
    /// </summary>
    private void InitializeArrays(int barCount)
    {
        _currentValues = new float[barCount];
        _targetValues = new float[barCount];
        _peakValues = new float[barCount];
        _peakHoldCounters = new int[barCount];
    }

    /// <summary>
    /// Animation tick handler - updates and renders the visualization
    /// </summary>
    private void OnAnimationTick(object? sender, EventArgs e)
    {
        // Smooth interpolation towards target values
        for (int i = 0; i < _currentValues.Length; i++)
        {
            // Interpolate current value towards target
            _currentValues[i] += (float)((_targetValues[i] - _currentValues[i]) * SmoothingFactor);

            // Update peak values
            if (_currentValues[i] > _peakValues[i])
            {
                _peakValues[i] = _currentValues[i];
                _peakHoldCounters[i] = 30; // Hold for 30 frames (~0.5 seconds)
            }
            else if (_peakHoldCounters[i] > 0)
            {
                _peakHoldCounters[i]--;
            }
            else
            {
                // Peak decay
                _peakValues[i] -= 0.02f;
                if (_peakValues[i] < 0) _peakValues[i] = 0;
            }

            // Decay target values when no new data
            _targetValues[i] *= 0.95f;
        }

        // Render the visualization
        Render();
    }

    /// <summary>
    /// Renders the spectrum visualization
    /// </summary>
    private void Render()
    {
        var dc = _drawingVisual.RenderOpen();

        try
        {
            var width = ActualWidth;
            var height = ActualHeight;

            if (width <= 0 || height <= 0)
                return;

            // Calculate bar dimensions
            var barWidth = (width - (BarCount - 1) * BarGap) / BarCount;
            if (barWidth < 1) barWidth = 1;

            // Create brushes
            Brush barBrush;
            if (UseGradient)
            {
                barBrush = new LinearGradientBrush(
                    BarColor,
                    Color.FromRgb(
                        (byte)(BarColor.R * 0.3),
                        (byte)(BarColor.G * 0.3),
                        (byte)(BarColor.B * 0.3)),
                    90);
            }
            else
            {
                barBrush = new SolidColorBrush(BarColor);
            }

            var peakBrush = new SolidColorBrush(PeakColor);

            // Draw each bar
            for (int i = 0; i < BarCount; i++)
            {
                var x = i * (barWidth + BarGap);
                var barHeight = Math.Max(2, _currentValues[i] * height);

                // Draw bar
                var barRect = new Rect(x, height - barHeight, barWidth, barHeight);
                dc.DrawRectangle(barBrush, null, barRect);

                // Draw peak indicator
                if (ShowPeaks && _peakValues[i] > 0.01f)
                {
                    var peakY = height - (_peakValues[i] * height);
                    var peakRect = new Rect(x, peakY, barWidth, 2);
                    dc.DrawRectangle(peakBrush, null, peakRect);
                }
            }
        }
        finally
        {
            dc.Close();
        }
    }

    /// <summary>
    /// Handles FFT data property changes
    /// </summary>
    private static void OnFftDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SpectrumVisualizer visualizer && e.NewValue is float[] newData)
        {
            visualizer.UpdateFftData(newData);
        }
    }

    /// <summary>
    /// Updates the target values from new FFT data
    /// </summary>
    private void UpdateFftData(float[] data)
    {
        if (data == null || data.Length == 0)
            return;

        // Map FFT data to bar count
        var step = Math.Max(1, data.Length / BarCount);

        for (int i = 0; i < BarCount && i * step < data.Length; i++)
        {
            // Average multiple FFT bins per bar
            float sum = 0;
            int count = 0;
            for (int j = 0; j < step && (i * step + j) < data.Length; j++)
            {
                sum += data[i * step + j];
                count++;
            }

            if (count > 0)
            {
                // Normalize and apply logarithmic scaling for better visualization
                var value = sum / count;
                value = (float)Math.Log10(1 + value * 10) / 2; // Log scale
                value = Math.Clamp(value, 0, 1);
                _targetValues[i] = value;
            }
        }
    }

    /// <summary>
    /// Handles bar count changes
    /// </summary>
    private static void OnBarCountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SpectrumVisualizer visualizer && e.NewValue is int count)
        {
            visualizer.InitializeArrays(count);
            Debug.WriteLine($"[SpectrumVisualizer] Bar count changed to: {count}");
        }
    }

    /// <summary>
    /// Handles IsActive changes
    /// </summary>
    private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SpectrumVisualizer visualizer && e.NewValue is bool isActive)
        {
            if (isActive)
            {
                visualizer._animationTimer.Start();
            }
            else
            {
                visualizer._animationTimer.Stop();
            }
            Debug.WriteLine($"[SpectrumVisualizer] IsActive: {isActive}");
        }
    }

    #endregion

    #region Overrides

    /// <summary>
    /// Handles size changes
    /// </summary>
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        Render();
    }

    #endregion
}
