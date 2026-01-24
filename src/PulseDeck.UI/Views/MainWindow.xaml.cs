// ============================================================================
// PulseDeck PRO 2026 - Main Window Code-Behind
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: UI event handlers (MVVM pattern - logic in ViewModel)
// Version: 2.5 - Professional DJ Edition
// ============================================================================

using System.Diagnostics;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PulseDeck.Core.Services;
using PulseDeck.UI.Services;
using PulseDeck.UI.ViewModels;

namespace PulseDeck.UI.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    #region Fields

    private readonly MainViewModel? _viewModel;
    private bool _isInitialized;
    private Storyboard? _marqueeStoryboard;
    private INotifyPropertyChanged? _marqueeViewModel;
    private bool _marqueeMeasureQueued;
    private System.Windows.Threading.DispatcherTimer? _marqueeRefreshTimer;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new MainWindow instance
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        ConfigureSweepAnimation();
        ConfigureMarquee();

        // Get ViewModel from DataContext (set by DI)
        _viewModel = DataContext as MainViewModel;
        _isInitialized = true;

        // Explicitly register drop handlers for layered window support
        DragDrop.AddPreviewDropHandler(this, Window_Drop);
        DragDrop.AddPreviewDragOverHandler(this, Window_DragOver);
        DragDrop.AddPreviewDragEnterHandler(this, Window_DragEnter);

        Debug.WriteLine("[MainWindow] Window created - PulseDeck PRO 2026");
    }

    /// <summary>
    /// Creates a new MainWindow with a specific ViewModel
    /// </summary>
    /// <param name="viewModel">The ViewModel to use</param>
    public MainWindow(MainViewModel viewModel) : this()
    {
        DataContext = viewModel;
        _viewModel = viewModel;

        Debug.WriteLine("[MainWindow] Window created with ViewModel");
    }

    private void ConfigureMarquee()
    {
        Loaded += (_, _) =>
        {
            HookMarqueeEvents();
            UpdateMarquee();
            StartMarqueeRefresh();
        };

        DataContextChanged += (_, _) =>
        {
            HookMarqueeEvents();
            UpdateMarquee();
        };
    }

    private void HookMarqueeEvents()
    {
        if (MarqueeHost != null)
        {
            MarqueeHost.SizeChanged -= MarqueeHost_SizeChanged;
            MarqueeHost.SizeChanged += MarqueeHost_SizeChanged;
        }

        if (MarqueeTextPrimary != null)
        {
            MarqueeTextPrimary.SizeChanged -= MarqueeText_SizeChanged;
            MarqueeTextPrimary.SizeChanged += MarqueeText_SizeChanged;
        }

        if (_marqueeViewModel != null)
        {
            _marqueeViewModel.PropertyChanged -= MarqueeViewModel_PropertyChanged;
        }

        _marqueeViewModel = DataContext as INotifyPropertyChanged;
        if (_marqueeViewModel != null)
        {
            _marqueeViewModel.PropertyChanged += MarqueeViewModel_PropertyChanged;
        }
    }

    private void MarqueeHost_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateMarquee();
    }

    private void MarqueeText_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateMarquee();
    }

    private void MarqueeViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.DisplayTitle))
        {
            Dispatcher.BeginInvoke(UpdateMarquee);
        }
    }

    private void StartMarqueeRefresh()
    {
        _marqueeRefreshTimer?.Stop();
        _marqueeRefreshTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };
        _marqueeRefreshTimer.Tick += (_, _) => UpdateMarquee();
        _marqueeRefreshTimer.Start();
    }

    private void UpdateMarquee()
    {
        if (MarqueeHost == null || MarqueeCanvas == null || MarqueeTextPrimary == null || MarqueeTextSecondary == null)
        {
            return;
        }

        var hostWidth = MarqueeHost.ActualWidth;
        var textWidth = MarqueeTextPrimary.ActualWidth;
        var textLength = MarqueeTextPrimary.Text?.Length ?? 0;

        if (hostWidth <= 0 || textWidth <= 0)
        {
            if (!_marqueeMeasureQueued)
            {
                _marqueeMeasureQueued = true;
                Dispatcher.BeginInvoke(() =>
                {
                    _marqueeMeasureQueued = false;
                    UpdateMarquee();
                }, System.Windows.Threading.DispatcherPriority.Loaded);
            }

            textWidth = MeasureMarqueeTextWidth();
            if (hostWidth <= 0 || textWidth <= 0)
            {
                return;
            }
        }

        _marqueeStoryboard?.Stop();

        var shouldScroll = textWidth > hostWidth || textLength > 20;
        if (!shouldScroll)
        {
            if (MarqueeCanvas.RenderTransform is not TranslateTransform idleTransform)
            {
                idleTransform = new TranslateTransform();
                MarqueeCanvas.RenderTransform = idleTransform;
            }

            idleTransform.X = 0;

            Canvas.SetLeft(MarqueeTextPrimary, 0);
            Canvas.SetLeft(MarqueeTextSecondary, 0);
            return;
        }

        var gap = 40.0;
        var from = 0.0;
        var to = -(textWidth + gap);
        var distance = Math.Abs(to - from);
        var pixelsPerSecond = 45.0;
        var duration = TimeSpan.FromSeconds(Math.Max(6.0, distance / pixelsPerSecond));

        if (MarqueeCanvas.RenderTransform is not TranslateTransform transform)
        {
            transform = new TranslateTransform();
            MarqueeCanvas.RenderTransform = transform;
        }

        Canvas.SetLeft(MarqueeTextPrimary, 0);
        Canvas.SetLeft(MarqueeTextSecondary, textWidth + gap);

        var animation = new DoubleAnimation(from, to, new Duration(duration))
        {
            RepeatBehavior = RepeatBehavior.Forever
        };

        _marqueeStoryboard = new Storyboard();
        _marqueeStoryboard.Children.Add(animation);
        Storyboard.SetTarget(animation, MarqueeCanvas);
        Storyboard.SetTargetProperty(animation, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
        _marqueeStoryboard.Begin();
    }

    private double MeasureMarqueeTextWidth()
    {
        if (MarqueeTextPrimary == null)
        {
            return 0;
        }

        var text = MarqueeTextPrimary.Text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        var dpi = VisualTreeHelper.GetDpi(this);
        var formattedText = new FormattedText(
            text,
            CultureInfo.CurrentUICulture,
            System.Windows.FlowDirection.LeftToRight,
            new Typeface(MarqueeTextPrimary.FontFamily, MarqueeTextPrimary.FontStyle,
                MarqueeTextPrimary.FontWeight, MarqueeTextPrimary.FontStretch),
            MarqueeTextPrimary.FontSize,
            MarqueeTextPrimary.Foreground,
            dpi.PixelsPerDip);

        return formattedText.WidthIncludingTrailingWhitespace;
    }

    /// <summary>
    /// Configures the CRT sweep animation without frozen Freezables.
    /// </summary>
    private void ConfigureSweepAnimation()
    {
        if (SweepOverlayRect == null)
        {
            return;
        }

        var transform = new TranslateTransform(-200, 0);
        SweepOverlayRect.RenderTransform = transform;

        var animation = new DoubleAnimation
        {
            From = -200,
            To = 600,
            Duration = TimeSpan.FromSeconds(4),
            RepeatBehavior = RepeatBehavior.Forever
        };

        transform.BeginAnimation(TranslateTransform.XProperty, animation);
    }

    #endregion

    #region Window Control Handlers

    /// <summary>
    /// Minimizes the window
    /// </summary>
    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    /// <summary>
    /// Closes the application safely
    /// </summary>
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Debug.WriteLine("[MainWindow] Close button clicked");
        try
        {
            _viewModel?.Cleanup();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MainWindow] Cleanup error: {ex.Message}");
        }
        finally
        {
            Application.Current.Shutdown();
        }
    }

    #endregion

    #region Help Menu Handlers

    /// <summary>
    /// Shows the About dialog
    /// </summary>
    private void HelpAbout_Click(object sender, RoutedEventArgs e)
    {
        var aboutWindow = new AboutWindow { Owner = this };
        aboutWindow.ShowDialog();
    }

    /// <summary>
    /// Shows keyboard shortcuts help
    /// </summary>
    private void HelpShortcuts_Click(object sender, RoutedEventArgs e)
    {
        var shortcutsWindow = new ShortcutsWindow { Owner = this };
        shortcutsWindow.ShowDialog();
    }

    /// <summary>
    /// Shows format support information
    /// </summary>
    private void HelpFormats_Click(object sender, RoutedEventArgs e)
    {
        var formatsWindow = new FormatsWindow { Owner = this };
        formatsWindow.ShowDialog();
    }

    /// <summary>
    /// Opens the PulseDeck Dev Kit guide.
    /// </summary>
    private void HelpDevKit_Click(object sender, RoutedEventArgs e)
    {
        OpenDocsFile("DEVKIT.md");
    }

    /// <summary>
    /// Opens the PulseDeck Theme guide.
    /// </summary>
    private void HelpThemeGuide_Click(object sender, RoutedEventArgs e)
    {
        OpenDocsFile("THEME-FORMAT.md");
    }

    /// <summary>
    /// Opens the website in default browser
    /// </summary>
    private void HelpWebsite_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://kindware.dev",
                UseShellExecute = true
            });
        }
        catch { /* Ignore browser launch failures */ }
    }

    /// <summary>
    /// Opens GitHub repository
    /// </summary>
    private void HelpGitHub_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://github.com/LAZYFROG-KZ/PulseDeck",
                UseShellExecute = true
            });
        }
        catch { /* Ignore browser launch failures */ }
    }

    private static void OpenDocsFile(string fileName)
    {
        try
        {
            var docsService = App.Services?.GetService(typeof(ILocalDocsService)) as ILocalDocsService;
            if (docsService == null)
            {
                MessageBox.Show(
                    "Docs service is unavailable.",
                    "PulseDeck Docs",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            docsService.OpenDocsFile(fileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to open documentation:\n{ex.Message}",
                "PulseDeck Docs",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    #endregion

    #region Window Event Handlers

    /// <summary>
    /// Enables window dragging by clicking anywhere on the title bar area
    /// </summary>
    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        var mousePos = e.GetPosition(this);
        if (mousePos.Y < 35)
        {
            if (e.ClickCount == 2)
            {
                WindowState = WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
            }
            else
            {
                try
                {
                    DragMove();
                }
                catch { /* Ignore drag errors */ }
            }
        }
    }

    /// <summary>
    /// Handles files entering the drag zone
    /// </summary>
    private void Window_DragEnter(object sender, DragEventArgs e)
    {
        Debug.WriteLine($"[MainWindow] DragEnter event");
        
        // Accept all drops
        e.Effects = DragDropEffects.Copy;
        e.Handled = true;
    }

    /// <summary>
    /// Handles files being dragged over the window
    /// </summary>
    private void Window_DragOver(object sender, DragEventArgs e)
    {
        // Accept all drops
        e.Effects = DragDropEffects.Copy;
        e.Handled = true;
    }

    /// <summary>
    /// Handles files being dropped onto the window
    /// </summary>
    private async void Window_Drop(object sender, DragEventArgs e)
    {
        try
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var files = (string[]?)e.Data.GetData(DataFormats.FileDrop);
                
                if (files != null && files.Length > 0)
                {
                    // Get ViewModel from DataContext at drop time
                    var viewModel = DataContext as MainViewModel;
                    if (viewModel != null)
                    {
                        Debug.WriteLine($"[MainWindow] Dropping {files.Length} items");
                        await viewModel.HandleDroppedFilesAsync(files);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MainWindow] Drop error: {ex.Message}");
        }
        e.Handled = true;
    }

    #endregion

    #region Seek Bar Event Handlers

    /// <summary>
    /// Handles seek slider mouse up to trigger seek
    /// </summary>
    private void SeekSlider_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel != null && sender is System.Windows.Controls.Slider slider)
        {
            var position = slider.Value;
            Debug.WriteLine($"[MainWindow] Seek to: {position:F2}s");
            _viewModel.SeekCommand.Execute(position);
        }
    }

    #endregion

    #region Playlist Event Handlers

    /// <summary>
    /// Handles double-click on playlist item to play track
    /// </summary>
    private void Playlist_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel?.SelectedTrack != null)
        {
            Debug.WriteLine($"[MainWindow] Double-clicked: {_viewModel.SelectedTrack.DisplayName}");
            _viewModel.PlaySelectedCommand.Execute(null);
        }
    }

    #endregion

    #region Visualizer Event Handlers

    /// <summary>
    /// Handles click on visualizer to cycle modes
    /// </summary>
    private void Visualizer_Click(object sender, MouseButtonEventArgs e)
    {
        _viewModel?.CycleVisualizerModeCommand.Execute(null);
        Debug.WriteLine("[MainWindow] Visualizer mode cycled");
    }

    #endregion

    #region Skin/Theme Event Handlers

    /// <summary>
    /// Handles skin selector combo box selection change
    /// </summary>
    private void SkinSelector_Changed(object sender, SelectionChangedEventArgs e)
    {
        // Skip during initialization
        if (!_isInitialized) return;
        
        if (sender is System.Windows.Controls.ComboBox comboBox && comboBox.SelectedItem is string themeName)
        {
            Debug.WriteLine($"[MainWindow] Theme selection: {themeName}");
            
            // Apply theme via service if available
            var themeService = App.Services?.GetService(typeof(IThemeService)) as IThemeService;
            
            if (themeService != null)
            {
                themeService.SetTheme(themeName);
                _viewModel?.SetStatus($"Theme: {themeName} applied");
            }
        }
    }

    #endregion

    #region Window Lifecycle

    /// <summary>
    /// Called when the window is closing
    /// </summary>
    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        Debug.WriteLine("[MainWindow] Window closing");

        try
        {
            _viewModel?.Cleanup();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MainWindow] Cleanup error: {ex.Message}");
        }

        base.OnClosing(e);
    }

    #endregion

    #region Keyboard Shortcuts

    /// <summary>
    /// Handles keyboard shortcuts for the player
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (_viewModel == null)
        {
            base.OnKeyDown(e);
            return;
        }

        switch (e.Key)
        {
            // Space - Play/Pause
            case Key.Space:
                _viewModel.PlayPauseCommand.Execute(null);
                e.Handled = true;
                break;

            // S - Stop
            case Key.S:
                _viewModel.StopCommand.Execute(null);
                e.Handled = true;
                break;

            // M - Mute
            case Key.M:
                _viewModel.MuteCommand.Execute(null);
                e.Handled = true;
                break;

            // O - Open files
            case Key.O:
                _viewModel.AddFilesCommand.Execute(null);
                e.Handled = true;
                break;

            // F - Toggle shuffle
            case Key.F:
                _viewModel.IsShuffleEnabled = !_viewModel.IsShuffleEnabled;
                e.Handled = true;
                break;

            // R - Cycle repeat mode / Ctrl+R - Toggle Radio
            case Key.R:
                if (Keyboard.Modifiers == ModifierKeys.Control)
                {
                    _viewModel.IsRadioVisible = !_viewModel.IsRadioVisible;
                }
                else
                {
                    _viewModel.CycleRepeatModeCommand.Execute(null);
                }
                e.Handled = true;
                break;

            // E - Toggle EQ
            case Key.E:
                _viewModel.IsEqVisible = !_viewModel.IsEqVisible;
                e.Handled = true;
                break;

            // D - Toggle DJ
            case Key.D:
                _viewModel.IsDjVisible = !_viewModel.IsDjVisible;
                e.Handled = true;
                break;

            // Left - Seek back 5 seconds
            case Key.Left:
                if (Keyboard.Modifiers == ModifierKeys.Shift)
                {
                    _viewModel.PreviousCommand.Execute(null);
                }
                else
                {
                    var newPos = Math.Max(0, _viewModel.PositionSeconds - 5);
                    _viewModel.SeekCommand.Execute(newPos);
                }
                e.Handled = true;
                break;

            // Right - Seek forward 5 seconds
            case Key.Right:
                if (Keyboard.Modifiers == ModifierKeys.Shift)
                {
                    _viewModel.NextCommand.Execute(null);
                }
                else
                {
                    var newPos = Math.Min(_viewModel.DurationSeconds, _viewModel.PositionSeconds + 5);
                    _viewModel.SeekCommand.Execute(newPos);
                }
                e.Handled = true;
                break;

            // Up - Volume up
            case Key.Up:
                _viewModel.VolumeUpCommand.Execute(null);
                e.Handled = true;
                break;

            // Down - Volume down
            case Key.Down:
                _viewModel.VolumeDownCommand.Execute(null);
                e.Handled = true;
                break;

            // Delete - Remove selected
            case Key.Delete:
                _viewModel.RemoveSelectedCommand.Execute(null);
                e.Handled = true;
                break;

            // Enter - Play selected
            case Key.Enter:
                _viewModel.PlaySelectedCommand.Execute(null);
                e.Handled = true;
                break;

            // F1 - Help
            case Key.F1:
                HelpAbout_Click(this, new RoutedEventArgs());
                e.Handled = true;
                break;

            // Escape - Minimize
            case Key.Escape:
                WindowState = WindowState.Minimized;
                e.Handled = true;
                break;
        }

        base.OnKeyDown(e);
    }

    #endregion
}
