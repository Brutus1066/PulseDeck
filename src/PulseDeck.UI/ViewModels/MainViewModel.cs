// ============================================================================
// PulseDeck - Main Window ViewModel
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Primary ViewModel for the main player window
// ============================================================================

using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using PulseDeck.Core.Audio;
using PulseDeck.Core.Models;
using PulseDeck.Core.Radio;
using PulseDeck.Core.Services;
using PulseDeck.UI.Services;

namespace PulseDeck.UI.ViewModels;

/// <summary>
/// Primary ViewModel for the main PulseDeck player window.
/// Orchestrates audio playback, playlist management, and UI state.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    #region Fields

    private readonly ILogger<MainViewModel> _logger;
    private readonly IAudioService _audioService;
    private readonly IPlaylistService _playlistService;
    private readonly PulseDeck.UI.Services.IShortcutService _shortcutService;
    private readonly ILocalDocsService _localDocsService;
    private readonly IRadioService _radioService;
    private readonly IThemeService _themeService;
    private readonly DispatcherTimer _uiUpdateTimer;
    private DateTime _radioSessionStart;
    private bool _isLoopSeeking;

    #endregion

    #region Observable Properties

    // ========================================
    // Playback State Properties
    // ========================================

    /// <summary>
    /// Whether audio is currently playing
    /// </summary>
    [ObservableProperty]
    private bool _isPlaying;

    /// <summary>
    /// Whether audio is paused
    /// </summary>
    [ObservableProperty]
    private bool _isPaused;

    /// <summary>
    /// Current playback position in seconds
    /// </summary>
    [ObservableProperty]
    private double _positionSeconds;

    /// <summary>
    /// Total duration in seconds
    /// </summary>
    [ObservableProperty]
    private double _durationSeconds;

    /// <summary>
    /// Formatted current position (MM:SS)
    /// </summary>
    [ObservableProperty]
    private string _positionDisplay = "0:00";

    /// <summary>
    /// Formatted total duration (MM:SS)
    /// </summary>
    [ObservableProperty]
    private string _durationDisplay = "0:00";

    /// <summary>
    /// Current volume (0-100)
    /// </summary>
    [ObservableProperty]
    private int _volume = 75;

    /// <summary>
    /// Whether audio is muted
    /// </summary>
    [ObservableProperty]
    private bool _isMuted;

    // ========================================
    // Track Information Properties
    // ========================================

    /// <summary>
    /// Currently playing track
    /// </summary>
    [ObservableProperty]
    private Track? _currentTrack;

    /// <summary>
    /// Display title (scrolling marquee text)
    /// </summary>
    [ObservableProperty]
    private string _displayTitle = "PulseDeck v1.1.0 - No track loaded";

    /// <summary>
    /// Bitrate display (e.g., "320 kbps")
    /// </summary>
    [ObservableProperty]
    private string _bitrateDisplay = "--- kbps";

    /// <summary>
    /// Sample rate display (e.g., "44.1 kHz")
    /// </summary>
    [ObservableProperty]
    private string _sampleRateDisplay = "-- kHz";

    /// <summary>
    /// Codec display (e.g., "MP3", "FLAC")
    /// </summary>
    [ObservableProperty]
    private string _codecDisplay = "---";

    // ========================================
    // Playlist Properties
    // ========================================

    /// <summary>
    /// Tracks in the current playlist
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Track> _playlistTracks = new();

    /// <summary>
    /// Selected track in the playlist
    /// </summary>
    [ObservableProperty]
    private Track? _selectedTrack;

    /// <summary>
    /// Currently selected playlist index
    /// </summary>
    [ObservableProperty]
    private int _selectedTrackIndex = -1;

    /// <summary>
    /// Playlist track count display
    /// </summary>
    [ObservableProperty]
    private string _playlistInfo = "0 tracks";

    // ========================================
    // Playback Mode Properties
    // ========================================

    /// <summary>
    /// Whether shuffle mode is enabled
    /// </summary>
    [ObservableProperty]
    private bool _isShuffleEnabled;

    /// <summary>
    /// Current repeat mode
    /// </summary>
    [ObservableProperty]
    private RepeatMode _repeatMode = RepeatMode.None;

    /// <summary>
    /// Repeat mode display text
    /// </summary>
    [ObservableProperty]
    private string _repeatModeDisplay = "OFF";

    // ========================================
    // Visualizer Properties
    // ========================================

    /// <summary>
    /// FFT data for spectrum visualization
    /// </summary>
    [ObservableProperty]
    private float[] _fftData = new float[64];

    /// <summary>
    /// Current visualizer mode (spectrum/oscilloscope)
    /// </summary>
    [ObservableProperty]
    private VisualizerMode _visualizerMode = VisualizerMode.Spectrum;

    // ========================================
    // VU Meter Properties
    // ========================================

    /// <summary>
    /// Left channel VU level (0-100)
    /// </summary>
    [ObservableProperty]
    private double _leftVuLevel;

    /// <summary>
    /// Right channel VU level (0-100)
    /// </summary>
    [ObservableProperty]
    private double _rightVuLevel;

    // ========================================
    // Equalizer Properties
    // ========================================

    /// <summary>
    /// Whether the EQ panel is visible
    /// </summary>
    [ObservableProperty]
    private bool _isEqVisible;

    /// <summary>
    /// Whether the equalizer is enabled
    /// </summary>
    [ObservableProperty]
    private bool _isEqEnabled = true;

    /// <summary>
    /// EQ Band 0 - 31 Hz
    /// </summary>
    [ObservableProperty]
    private double _eqBand0;

    /// <summary>
    /// EQ Band 1 - 63 Hz
    /// </summary>
    [ObservableProperty]
    private double _eqBand1;

    /// <summary>
    /// EQ Band 2 - 125 Hz
    /// </summary>
    [ObservableProperty]
    private double _eqBand2;

    /// <summary>
    /// EQ Band 3 - 250 Hz
    /// </summary>
    [ObservableProperty]
    private double _eqBand3;

    /// <summary>
    /// EQ Band 4 - 500 Hz
    /// </summary>
    [ObservableProperty]
    private double _eqBand4;

    /// <summary>
    /// EQ Band 5 - 1 kHz
    /// </summary>
    [ObservableProperty]
    private double _eqBand5;

    /// <summary>
    /// EQ Band 6 - 2 kHz
    /// </summary>
    [ObservableProperty]
    private double _eqBand6;

    /// <summary>
    /// EQ Band 7 - 4 kHz
    /// </summary>
    [ObservableProperty]
    private double _eqBand7;

    /// <summary>
    /// EQ Band 8 - 8 kHz
    /// </summary>
    [ObservableProperty]
    private double _eqBand8;

    /// <summary>
    /// EQ Band 9 - 16 kHz
    /// </summary>
    [ObservableProperty]
    private double _eqBand9;

    /// <summary>
    /// EQ Preamp gain (-12 to +12 dB)
    /// </summary>
    [ObservableProperty]
    private double _eqPreamp;

    /// <summary>
    /// Available EQ presets
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<string> _eqPresets = new()
    {
        "Flat", "Rock", "Pop", "Jazz", "Classical", "Bass Boost",
        "Treble Boost", "Vocal", "Electronic", "Hip-Hop", "Acoustic", "Loudness", "Dance"
    };

    /// <summary>
    /// Currently selected EQ preset
    /// </summary>
    [ObservableProperty]
    private string _selectedEqPreset = "Flat";

    // ========================================
    // DJ Tools Properties
    // ========================================

    /// <summary>
    /// Whether the DJ panel is visible
    /// </summary>
    [ObservableProperty]
    private bool _isDjVisible;

    /// <summary>
    /// Pitch/tempo adjustment percentage (-50 to +50)
    /// </summary>
    [ObservableProperty]
    private double _pitchAdjust;

    /// <summary>
    /// Whether loop mode is enabled
    /// </summary>
    [ObservableProperty]
    private bool _isLoopEnabled;

    /// <summary>
    /// Loop start position in seconds
    /// </summary>
    [ObservableProperty]
    private double _loopAPosition;

    /// <summary>
    /// Loop end position in seconds
    /// </summary>
    [ObservableProperty]
    private double _loopBPosition;

    /// <summary>
    /// Cue point 1 position
    /// </summary>
    [ObservableProperty]
    private double _cue1Position;

    /// <summary>
    /// Cue point 2 position
    /// </summary>
    [ObservableProperty]
    private double _cue2Position;

    /// <summary>
    /// Cue point 3 position
    /// </summary>
    [ObservableProperty]
    private double _cue3Position;

    /// <summary>
    /// Cue point 4 position
    /// </summary>
    [ObservableProperty]
    private double _cue4Position;

    // ========================================
    // Radio Streaming Properties
    // ========================================

    /// <summary>
    /// Whether the Radio panel is visible
    /// </summary>
    [ObservableProperty]
    private bool _isRadioVisible;

    /// <summary>
    /// Whether connected to a radio stream
    /// </summary>
    [ObservableProperty]
    private bool _isRadioConnected;

    /// <summary>
    /// Radio stream URL input
    /// </summary>
    [ObservableProperty]
    private string _radioStreamUrl = "";

    /// <summary>
    /// Currently playing station info (ICY metadata)
    /// </summary>
    [ObservableProperty]
    private string _radioNowPlaying = "No station";

    /// <summary>
    /// Current station name
    /// </summary>
    [ObservableProperty]
    private string _radioStationName = "";

    /// <summary>
    /// Stream buffer level 0-100
    /// </summary>
    [ObservableProperty]
    private int _radioBufferLevel;

    /// <summary>
    /// Radio connection status message
    /// </summary>
    [ObservableProperty]
    private string _radioStatus = "Disconnected";

    /// <summary>
    /// Radio signal percentage (0-100)
    /// </summary>
    [ObservableProperty]
    private double _radioSignalPercent;

    /// <summary>
    /// Radio signal label (Weak/Medium/Strong)
    /// </summary>
    [ObservableProperty]
    private string _radioSignalLabel = "--";

    /// <summary>
    /// Radio session display (HH:MM:SS)
    /// </summary>
    [ObservableProperty]
    private string _radioSessionDisplay = "0:00";

    /// <summary>
    /// Favorite radio stations
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<RadioStation> _radioFavorites = new();

    // ========================================
    // Theme Properties
    // ========================================

    /// <summary>
    /// Available theme names
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<string> _availableThemes = new()
    {
        "WinAmp Classic", "Neon Glow", "Dark Modern"
    };

    /// <summary>
    /// Current theme name
    /// </summary>
    [ObservableProperty]
    private string _currentThemeName = "WinAmp Classic";

    // ========================================
    // Skin Properties (Legacy - for compatibility)
    // ========================================

    /// <summary>
    /// Currently active skin
    /// </summary>
    [ObservableProperty]
    private Skin _currentSkin = Skin.PulseClassic;

    /// <summary>
    /// Available skins
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Skin> _availableSkins = new(Skin.AllPresets);

    // ========================================
    // Window Properties
    // ========================================

    /// <summary>
    /// Window title
    /// </summary>
    [ObservableProperty]
    private string _windowTitle = "PulseDeck";

    /// <summary>
    /// Count of available themes.
    /// </summary>
    [ObservableProperty]
    private int _themeCount;

    /// <summary>
    /// Count of loaded DJ plugins.
    /// </summary>
    [ObservableProperty]
    private int _pluginCount;

    /// <summary>
    /// Theme registry displayed in the Dev Hub.
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<DevHubEntry> _themeRegistry = new();

    /// <summary>
    /// DJ plugin registry displayed in the Dev Hub.
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<DevHubEntry> _pluginRegistry = new();

    /// <summary>
    /// Theme pack validation checklist displayed in the Dev Hub.
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<string> _themePackChecklist = new();

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new MainViewModel instance
    /// </summary>
    /// <param name="logger">Logger for diagnostics</param>
    /// <param name="audioService">Audio playback service</param>
    /// <param name="playlistService">Playlist management service</param>
    /// <param name="shortcutService">Desktop shortcut service</param>
    /// <param name="localDocsService">Local documentation service</param>
    /// <param name="radioService">Internet radio streaming service</param>
    /// <param name="themeService">Theme service for UI themes</param>
    public MainViewModel(
        ILogger<MainViewModel> logger,
        IAudioService audioService,
        IPlaylistService playlistService,
        IShortcutService shortcutService,
        ILocalDocsService localDocsService,
        IRadioService radioService,
        IThemeService themeService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        _playlistService = playlistService ?? throw new ArgumentNullException(nameof(playlistService));
        _shortcutService = shortcutService ?? throw new ArgumentNullException(nameof(shortcutService));
        _localDocsService = localDocsService ?? throw new ArgumentNullException(nameof(localDocsService));
        _radioService = radioService ?? throw new ArgumentNullException(nameof(radioService));
        _themeService = themeService ?? throw new ArgumentNullException(nameof(themeService));

        // Subscribe to audio events
        _audioService.PlaybackStateChanged += OnPlaybackStateChanged;
        _audioService.PositionChanged += OnPositionChanged;
        _audioService.TrackEnded += OnTrackEnded;
        _audioService.FftDataAvailable += OnFftDataAvailable;
        _audioService.VolumeChanged += OnVolumeChanged;
        _audioService.ErrorOccurred += OnAudioError;

        // Subscribe to playlist events
        _playlistService.PlaylistChanged += OnPlaylistChanged;
        _playlistService.CurrentTrackChanged += OnCurrentTrackChanged;

        // Subscribe to radio events
        _radioService.StateChanged += OnRadioStateChanged;
        _radioService.MetadataReceived += OnRadioMetadataReceived;

        // Setup UI update timer for smooth animations
        _uiUpdateTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(50)
        };
        _uiUpdateTimer.Tick += OnUiUpdateTick;

        // Initialize volume from audio service and sync to radio service
        Volume = (int)(_audioService.Volume * 100);
        _radioService.Volume = _audioService.Volume;

        // Sync theme list from ThemeService so UI reflects actual themes
        AvailableThemes = new ObservableCollection<string>(_themeService.AvailableThemes);
        if (!string.IsNullOrWhiteSpace(_themeService.CurrentThemeName))
        {
            CurrentThemeName = _themeService.CurrentThemeName;
        }

        _themeService.ThemeChanged += (_, args) =>
        {
            CurrentThemeName = args.NewThemeName;
        };

        // Populate Dev Hub registries
        ThemeRegistry = new ObservableCollection<DevHubEntry>
        {
            new()
            {
                Name = "WinAmp Classic",
                Author = "LAZYFROG-KZ",
                Version = "2.6.0",
                Status = "Built-in"
            },
            new()
            {
                Name = "Neon Glow",
                Author = "LAZYFROG-KZ",
                Version = "2.6.0",
                Status = "Built-in"
            },
            new()
            {
                Name = "Dark Modern",
                Author = "LAZYFROG-KZ",
                Version = "2.6.0",
                Status = "Built-in"
            }
        };

        PluginRegistry = new ObservableCollection<DevHubEntry>
        {
            new()
            {
                Name = "Core DJ Tools",
                Author = "PulseDeck Team",
                Version = "2.6.0",
                Status = "Built-in"
            },
            new()
            {
                Name = "EQ Engine",
                Author = "PulseDeck Team",
                Version = "2.6.0",
                Status = "Built-in"
            },
            new()
            {
                Name = "Spectrum/VU Suite",
                Author = "PulseDeck Team",
                Version = "2.6.0",
                Status = "Built-in"
            },
            new()
            {
                Name = "Radio Streaming",
                Author = "PulseDeck Team",
                Version = "1.1.0",
                Status = "Built-in"
            }
        };

        ThemePackChecklist = new ObservableCollection<string>
        {
            "Manifest present (theme.json)",
            "Palette keys verified",
            "Brush resources resolved",
            "Classic bevel style",
            "No flat/vibecode UI",
            "Branding preserved"
        };

        // Initialize dev metrics
        ThemeCount = ThemeRegistry.Count;
        PluginCount = PluginRegistry.Count;

        // DEBUG: Log initialization
        Debug.WriteLine("[MainViewModel] MainViewModel initialized");
        _logger.LogInformation("MainViewModel initialized");
    }

    #endregion

    #region Commands - Playback Control

    /// <summary>
    /// Toggles play/pause state
    /// </summary>
    [RelayCommand]
    private void PlayPause()
    {
        Debug.WriteLine("[MainViewModel] PlayPause command executed");

        if (!IsPlaying && CurrentTrack == null && PlaylistTracks.Count > 0)
        {
            // If nothing playing, start from first track
            var track = _playlistService.SelectTrack(0);
            if (track != null)
            {
                _ = PlayTrackAsync(track);
            }
        }
        else
        {
            _audioService.TogglePlayPause();
        }
    }

    /// <summary>
    /// Stops playback
    /// </summary>
    [RelayCommand]
    private void Stop()
    {
        Debug.WriteLine("[MainViewModel] Stop command executed");
        _audioService.Stop();
        PositionSeconds = 0;
        PositionDisplay = "0:00";
    }

    /// <summary>
    /// Skips to previous track
    /// </summary>
    [RelayCommand]
    private void Previous()
    {
        Debug.WriteLine("[MainViewModel] Previous command executed");

        // If more than 3 seconds into track, restart current track
        if (_audioService.Position.TotalSeconds > 3)
        {
            _audioService.Seek(TimeSpan.Zero);
            return;
        }

        var track = _playlistService.PreviousTrack();
        if (track != null)
        {
            _ = PlayTrackAsync(track);
        }
    }

    /// <summary>
    /// Skips to next track
    /// </summary>
    [RelayCommand]
    private void Next()
    {
        Debug.WriteLine("[MainViewModel] Next command executed");
        var track = _playlistService.NextTrack();
        if (track != null)
        {
            _ = PlayTrackAsync(track);
        }
    }

    /// <summary>
    /// Seeks to a position in the track
    /// </summary>
    [RelayCommand]
    private void Seek(double position)
    {
        Debug.WriteLine($"[MainViewModel] Seek command: {position}s");
        _audioService.Seek(TimeSpan.FromSeconds(position));
    }

    #endregion

    #region Commands - Volume Control

    /// <summary>
    /// Sets the volume for both audio and radio services
    /// </summary>
    partial void OnVolumeChanged(int value)
    {
        var normalizedVolume = value / 100f;
        _audioService.Volume = normalizedVolume;
        _radioService.Volume = normalizedVolume;
    }

    /// <summary>
    /// Applies EQ preset when selected
    /// </summary>
    partial void OnSelectedEqPresetChanged(string value)
    {
        Debug.WriteLine($"[MainViewModel] Applying EQ preset: {value}");
        ApplyEqPreset(value);
    }

    /// <summary>
    /// Applies an EQ preset by name
    /// </summary>
    private void ApplyEqPreset(string presetName)
    {
        // EQ preset values: { Preamp, 31Hz, 63Hz, 125Hz, 250Hz, 500Hz, 1kHz, 2kHz, 4kHz, 8kHz, 16kHz }
        var presets = new Dictionary<string, double[]>
        {
            ["Flat"] = new double[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            ["Rock"] = new double[] { 0, 5, 4, 3, 1, -1, 1, 3, 4, 5, 5 },
            ["Pop"] = new double[] { 0, -2, 0, 2, 4, 5, 4, 2, 0, -1, -2 },
            ["Jazz"] = new double[] { 0, 3, 2, 1, 2, -2, -2, 0, 2, 3, 4 },
            ["Classical"] = new double[] { 0, 4, 3, 2, 1, -1, -1, 0, 2, 3, 4 },
            ["Bass Boost"] = new double[] { 0, 8, 6, 5, 3, 1, 0, 0, 0, 0, 0 },
            ["Treble Boost"] = new double[] { 0, 0, 0, 0, 0, 0, 2, 4, 6, 8, 9 },
            ["Vocal"] = new double[] { 0, -2, -2, 0, 3, 5, 5, 3, 1, 0, -2 },
            ["Electronic"] = new double[] { 0, 5, 4, 2, 0, -2, 2, 1, 3, 4, 5 },
            ["Hip-Hop"] = new double[] { 0, 6, 5, 3, 1, -1, -1, 2, 1, 3, 3 },
            ["Acoustic"] = new double[] { 0, 4, 3, 2, 1, 2, 2, 3, 2, 3, 3 },
            ["Loudness"] = new double[] { 3, 6, 4, 0, 0, -2, 0, -1, -2, 5, 3 },
            ["Dance"] = new double[] { 0, 6, 5, 3, 0, 0, -2, -1, 2, 4, 5 }
        };

        if (presets.TryGetValue(presetName, out var values) && values.Length == 11)
        {
            EqPreamp = values[0];
            EqBand0 = values[1];
            EqBand1 = values[2];
            EqBand2 = values[3];
            EqBand3 = values[4];
            EqBand4 = values[5];
            EqBand5 = values[6];
            EqBand6 = values[7];
            EqBand7 = values[8];
            EqBand8 = values[9];
            EqBand9 = values[10];
            
            Debug.WriteLine($"[MainViewModel] EQ preset '{presetName}' applied successfully");
        }
    }

    /// <summary>
    /// Toggles mute state
    /// </summary>
    [RelayCommand]
    private void ToggleMute()
    {
        Debug.WriteLine("[MainViewModel] ToggleMute command executed");
        _audioService.ToggleMute();
    }

    /// <summary>
    /// Mute command (alias for ToggleMute)
    /// </summary>
    [RelayCommand]
    private void Mute()
    {
        ToggleMute();
    }

    /// <summary>
    /// Increases volume
    /// </summary>
    [RelayCommand]
    private void VolumeUp()
    {
        Volume = Math.Min(100, Volume + 5);
    }

    /// <summary>
    /// Decreases volume
    /// </summary>
    [RelayCommand]
    private void VolumeDown()
    {
        Volume = Math.Max(0, Volume - 5);
    }

    #endregion

    #region Commands - Playlist Control

    /// <summary>
    /// Adds files to the playlist via file dialog
    /// </summary>
    [RelayCommand]
    private async Task AddFilesAsync()
    {
        Debug.WriteLine("[MainViewModel] AddFiles command executed");

        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Add Audio Files",
            Filter = "Audio Files|*.mp3;*.wav;*.flac;*.ogg;*.wma;*.aac;*.m4a|All Files|*.*",
            Multiselect = true
        };

        if (dialog.ShowDialog() == true)
        {
            IsBusy = true;
            SetStatus("Adding files...");

            try
            {
                await _playlistService.AddFilesAsync(dialog.FileNames);
                RefreshPlaylistDisplay();
                SetStatus($"Added {dialog.FileNames.Length} files");
            }
            catch (Exception ex)
            {
                SetError($"Failed to add files: {ex.Message}");
                _logger.LogError(ex, "Failed to add files");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    /// <summary>
    /// Adds a folder to the playlist
    /// </summary>
    [RelayCommand]
    private async Task AddFolderAsync()
    {
        Debug.WriteLine("[MainViewModel] AddFolder command executed");

        var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Select folder containing audio files",
            ShowNewFolderButton = false
        };

        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            IsBusy = true;
            SetStatus("Scanning folder...");

            try
            {
                await _playlistService.AddFolderAsync(dialog.SelectedPath);
                RefreshPlaylistDisplay();
                SetStatus("Folder added");
            }
            catch (Exception ex)
            {
                SetError($"Failed to add folder: {ex.Message}");
                _logger.LogError(ex, "Failed to add folder");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    /// <summary>
    /// Removes selected track from playlist
    /// </summary>
    [RelayCommand]
    private void RemoveSelected()
    {
        if (SelectedTrackIndex >= 0)
        {
            Debug.WriteLine($"[MainViewModel] Removing track at index {SelectedTrackIndex}");
            _playlistService.RemoveTrack(SelectedTrackIndex);
            RefreshPlaylistDisplay();
        }
    }

    /// <summary>
    /// Clears the playlist
    /// </summary>
    [RelayCommand]
    private void ClearPlaylist()
    {
        Debug.WriteLine("[MainViewModel] ClearPlaylist command executed");
        _audioService.Stop();
        _playlistService.ClearPlaylist();
        RefreshPlaylistDisplay();
        CurrentTrack = null;
        DisplayTitle = "PulseDeck v1.1.0 - No track loaded";
    }

    /// <summary>
    /// Plays the selected track
    /// </summary>
    [RelayCommand]
    private async Task PlaySelectedAsync()
    {
        if (SelectedTrack != null)
        {
            var track = _playlistService.SelectTrack(SelectedTrackIndex);
            if (track != null)
            {
                await PlayTrackAsync(track);
            }
        }
    }

    partial void OnPitchAdjustChanged(double value)
    {
        _audioService.SetPitchAdjust(value);
    }

    /// <summary>
    /// Toggles shuffle mode
    /// </summary>
    [RelayCommand]
    private void ToggleShuffle()
    {
        IsShuffleEnabled = !IsShuffleEnabled;
        _playlistService.IsShuffleEnabled = IsShuffleEnabled;
        Debug.WriteLine($"[MainViewModel] Shuffle: {IsShuffleEnabled}");
    }

    /// <summary>
    /// Cycles through repeat modes
    /// </summary>
    [RelayCommand]
    private void CycleRepeatMode()
    {
        RepeatMode = RepeatMode switch
        {
            RepeatMode.None => RepeatMode.All,
            RepeatMode.All => RepeatMode.One,
            RepeatMode.One => RepeatMode.None,
            _ => RepeatMode.None
        };

        _playlistService.RepeatMode = RepeatMode;
        RepeatModeDisplay = RepeatMode switch
        {
            RepeatMode.All => "ALL",
            RepeatMode.One => "ONE",
            _ => "OFF"
        };

        Debug.WriteLine($"[MainViewModel] Repeat mode: {RepeatMode}");
    }

    /// <summary>
    /// Saves playlist to M3U file
    /// </summary>
    [RelayCommand]
    private async Task SavePlaylistAsync()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "Save Playlist",
            Filter = "M3U Playlist|*.m3u|PLS Playlist|*.pls",
            DefaultExt = ".m3u"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                if (dialog.FilterIndex == 1)
                {
                    await _playlistService.SaveM3UAsync(dialog.FileName);
                }
                else
                {
                    await _playlistService.SavePLSAsync(dialog.FileName);
                }
                SetStatus($"Playlist saved to {Path.GetFileName(dialog.FileName)}");
            }
            catch (Exception ex)
            {
                SetError($"Failed to save playlist: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Loads a playlist file
    /// </summary>
    [RelayCommand]
    private async Task LoadPlaylistAsync()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Load Playlist",
            Filter = "Playlist Files|*.m3u;*.pls|M3U Playlist|*.m3u|PLS Playlist|*.pls"
        };

        if (dialog.ShowDialog() == true)
        {
            IsBusy = true;
            SetStatus("Loading playlist...");

            try
            {
                Playlist playlist;
                if (dialog.FileName.EndsWith(".pls", StringComparison.OrdinalIgnoreCase))
                {
                    playlist = await _playlistService.LoadPLSAsync(dialog.FileName);
                }
                else
                {
                    playlist = await _playlistService.LoadM3UAsync(dialog.FileName);
                }

                _playlistService.SetActivePlaylist(playlist);
                RefreshPlaylistDisplay();
                SetStatus($"Loaded {playlist.Count} tracks");
            }
            catch (Exception ex)
            {
                SetError($"Failed to load playlist: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    #endregion

    #region Commands - Visualizer

    /// <summary>
    /// Cycles through visualizer modes
    /// </summary>
    [RelayCommand]
    private void CycleVisualizerMode()
    {
        VisualizerMode = VisualizerMode switch
        {
            VisualizerMode.Spectrum => VisualizerMode.Oscilloscope,
            VisualizerMode.Oscilloscope => VisualizerMode.Spectrum,
            _ => VisualizerMode.Spectrum
        };
        Debug.WriteLine($"[MainViewModel] Visualizer mode: {VisualizerMode}");
    }

    #endregion

    #region Commands - Launcher

    /// <summary>
    /// Creates or updates the PulseDeck desktop shortcut.
    /// </summary>
    [RelayCommand]
    private void CreateDesktopShortcut()
    {
        try
        {
            _shortcutService.CreateDesktopShortcut();
            SetStatus("Desktop shortcut created");
        }
        catch (Exception ex)
        {
            SetStatus("Failed to create desktop shortcut");
            _logger.LogError(ex, "Failed to create desktop shortcut");
        }
    }

    #endregion

    #region Commands - Dev Kit

    /// <summary>
    /// Opens the Dev Kit documentation.
    /// </summary>
    [RelayCommand]
    private void OpenDevKit()
    {
        try
        {
            _localDocsService.OpenDocsFile("DEVKIT.md");
            SetStatus("Dev Kit guide opened");
        }
        catch (Exception ex)
        {
            SetStatus("Failed to open Dev Kit guide");
            _logger.LogError(ex, "Failed to open Dev Kit guide");
        }
    }

    /// <summary>
    /// Opens the Theme guide documentation.
    /// </summary>
    [RelayCommand]
    private void OpenThemeGuide()
    {
        try
        {
            _localDocsService.OpenDocsFile("THEMES.md");
            SetStatus("Theme guide opened");
        }
        catch (Exception ex)
        {
            SetStatus("Failed to open Theme guide");
            _logger.LogError(ex, "Failed to open Theme guide");
        }
    }

    /// <summary>
    /// Loads a theme pack (stub for future theme pack loader).
    /// </summary>
    [RelayCommand]
    private void LoadThemePack()
    {
        try
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Load Theme Pack",
                Filter = "PulseDeck Theme Pack|*.pdtheme;*.zip|All Files|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                SetStatus($"Theme pack queued: {System.IO.Path.GetFileName(dialog.FileName)}");
                _logger.LogInformation("Theme pack selected: {Path}", dialog.FileName);
                SetStatus("Theme pack loader is in design preview mode");
            }
        }
        catch (Exception ex)
        {
            SetStatus("Failed to load theme pack");
            _logger.LogError(ex, "Failed to load theme pack");
        }
    }

    /// <summary>
    /// Installs a plugin from a folder (stub for future plugin loader).
    /// </summary>
    [RelayCommand]
    private void InstallPluginFromFolder()
    {
        try
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Plugin Folder",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                SetStatus($"Plugin folder queued: {System.IO.Path.GetFileName(dialog.SelectedPath)}");
                _logger.LogInformation("Plugin folder selected: {Path}", dialog.SelectedPath);
                SetStatus("Plugin loader is in design preview mode");
            }
        }
        catch (Exception ex)
        {
            SetStatus("Failed to install plugin");
            _logger.LogError(ex, "Failed to install plugin from folder");
        }
    }

    #endregion

    #region Commands - Skin

    /// <summary>
    /// Changes the active skin
    /// </summary>
    [RelayCommand]
    private void ChangeSkin(Skin skin)
    {
        if (skin != null)
        {
            CurrentSkin = skin;
            Debug.WriteLine($"[MainViewModel] Skin changed to: {skin.Name}");
            _logger.LogInformation("Skin changed to: {Name}", skin.Name);
        }
    }

    #endregion

    #region Commands - DJ Tools

    /// <summary>
    /// Resets pitch to 0%
    /// </summary>
    [RelayCommand]
    private void ResetPitch()
    {
        PitchAdjust = 0;
        Debug.WriteLine("[MainViewModel] Pitch reset to 0%");
    }

    /// <summary>
    /// Sets loop start point (A)
    /// </summary>
    [RelayCommand]
    private void SetLoopA()
    {
        LoopAPosition = PositionSeconds;
        if (LoopBPosition > 0 && LoopBPosition <= LoopAPosition)
        {
            LoopBPosition = 0;
            IsLoopEnabled = false;
            SetStatus("Loop B cleared (B must be after A)");
        }
        Debug.WriteLine($"[MainViewModel] Loop A set at: {LoopAPosition:F2}s");
    }

    /// <summary>
    /// Sets loop end point (B)
    /// </summary>
    [RelayCommand]
    private void SetLoopB()
    {
        if (LoopAPosition <= 0)
        {
            LoopAPosition = PositionSeconds;
        }

        LoopBPosition = PositionSeconds;
        if (LoopBPosition > LoopAPosition)
        {
            IsLoopEnabled = true;
        }
        else
        {
            LoopBPosition = 0;
            IsLoopEnabled = false;
            SetStatus("Loop B must be after A");
        }
        Debug.WriteLine($"[MainViewModel] Loop B set at: {LoopBPosition:F2}s");
    }

    /// <summary>
    /// Jumps to cue point 1
    /// </summary>
    [RelayCommand]
    private void GotoCue1()
    {
        if (Cue1Position > 0)
        {
            _audioService.Seek(TimeSpan.FromSeconds(Cue1Position));
            Debug.WriteLine($"[MainViewModel] Jump to Cue 1: {Cue1Position:F2}s");
        }
    }

    /// <summary>
    /// Jumps to cue point 2
    /// </summary>
    [RelayCommand]
    private void GotoCue2()
    {
        if (Cue2Position > 0)
        {
            _audioService.Seek(TimeSpan.FromSeconds(Cue2Position));
            Debug.WriteLine($"[MainViewModel] Jump to Cue 2: {Cue2Position:F2}s");
        }
    }

    /// <summary>
    /// Jumps to cue point 3
    /// </summary>
    [RelayCommand]
    private void GotoCue3()
    {
        if (Cue3Position > 0)
        {
            _audioService.Seek(TimeSpan.FromSeconds(Cue3Position));
            Debug.WriteLine($"[MainViewModel] Jump to Cue 3: {Cue3Position:F2}s");
        }
    }

    /// <summary>
    /// Jumps to cue point 4
    /// </summary>
    [RelayCommand]
    private void GotoCue4()
    {
        if (Cue4Position > 0)
        {
            _audioService.Seek(TimeSpan.FromSeconds(Cue4Position));
            Debug.WriteLine($"[MainViewModel] Jump to Cue 4: {Cue4Position:F2}s");
        }
    }

    /// <summary>
    /// Sets a cue point at current position
    /// </summary>
    [RelayCommand]
    private void SetCue()
    {
        // This is called as a general set - specific cue will be set with modifier keys
        // For now, cycle through setting cues 1-4
        if (Cue1Position == 0)
        {
            Cue1Position = PositionSeconds;
            Debug.WriteLine($"[MainViewModel] Cue 1 set at: {Cue1Position:F2}s");
        }
        else if (Cue2Position == 0)
        {
            Cue2Position = PositionSeconds;
            Debug.WriteLine($"[MainViewModel] Cue 2 set at: {Cue2Position:F2}s");
        }
        else if (Cue3Position == 0)
        {
            Cue3Position = PositionSeconds;
            Debug.WriteLine($"[MainViewModel] Cue 3 set at: {Cue3Position:F2}s");
        }
        else if (Cue4Position == 0)
        {
            Cue4Position = PositionSeconds;
            Debug.WriteLine($"[MainViewModel] Cue 4 set at: {Cue4Position:F2}s");
        }
        else
        {
            // Reset all and start over
            Cue1Position = PositionSeconds;
            Cue2Position = 0;
            Cue3Position = 0;
            Cue4Position = 0;
            Debug.WriteLine($"[MainViewModel] Cue points reset, Cue 1 set at: {Cue1Position:F2}s");
        }
    }

    #endregion

    #region Commands - Radio Streaming

    /// <summary>
    /// Connects to a radio stream URL
    /// </summary>
    [RelayCommand]
    private async Task ConnectRadioAsync()
    {
        if (string.IsNullOrWhiteSpace(RadioStreamUrl))
        {
            SetStatus("Enter a stream URL");
            return;
        }

        Debug.WriteLine($"[MainViewModel] Connecting to radio: {RadioStreamUrl}");
        SetStatus("Resolving stream...");

        try
        {
            // Stop local playback if active
            if (IsPlaying)
            {
                _audioService.Stop();
            }

            var resolvedUrl = await ResolveRadioStreamUrlAsync(RadioStreamUrl);
            if (string.IsNullOrWhiteSpace(resolvedUrl))
            {
                SetStatus("Invalid or empty M3U playlist");
                return;
            }

            RadioStreamUrl = resolvedUrl;
            SetStatus("Connecting to stream...");
            await _radioService.ConnectAsync(resolvedUrl);

            // Ensure playback starts immediately for radio streams
            if (!_audioService.IsPlaying)
            {
                _audioService.Play();
            }
        }
        catch (Exception ex)
        {
            SetError($"Radio error: {ex.Message}");
            _logger.LogError(ex, "Failed to connect to radio stream");
        }
    }

    private static async Task<string?> ResolveRadioStreamUrlAsync(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;

        var trimmed = input.Trim();
        var isHttp = Uri.TryCreate(trimmed, UriKind.Absolute, out var inputUri) &&
                     (inputUri.Scheme == Uri.UriSchemeHttp || inputUri.Scheme == Uri.UriSchemeHttps);

        var isM3u = trimmed.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase);

        if (isHttp && isM3u)
        {
            using var http = new HttpClient();
            var content = await http.GetStringAsync(inputUri);
            return ExtractFirstStreamUrl(content, inputUri);
        }

        if (!isHttp && File.Exists(trimmed) && isM3u)
        {
            var content = await File.ReadAllTextAsync(trimmed);
            return ExtractFirstStreamUrl(content, null);
        }

        return trimmed;
    }

    private static string? ExtractFirstStreamUrl(string content, Uri? baseUri)
    {
        if (string.IsNullOrWhiteSpace(content)) return null;

        using var reader = new StringReader(content);
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#", StringComparison.Ordinal))
            {
                continue;
            }

            if (Uri.TryCreate(trimmed, UriKind.Absolute, out var absolute))
            {
                return absolute.ToString();
            }

            if (baseUri != null && Uri.TryCreate(baseUri, trimmed, out var combined))
            {
                return combined.ToString();
            }

            return trimmed;
        }

        return null;
    }

    /// <summary>
    /// Disconnects from the current radio stream
    /// </summary>
    [RelayCommand]
    private void DisconnectRadio()
    {
        Debug.WriteLine("[MainViewModel] Disconnecting from radio");
        _radioService.Disconnect();
        RadioNowPlaying = "No station";
        RadioStationName = "";
        RadioStatus = "Disconnected";
        IsRadioConnected = false;
    }

    /// <summary>
    /// Browse for a local M3U/M3U8 playlist file
    /// </summary>
    [RelayCommand]
    private void BrowseM3u()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Select M3U Playlist",
            Filter = "Playlist Files (*.m3u;*.m3u8)|*.m3u;*.m3u8|All Files (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() == true)
        {
            RadioStreamUrl = dialog.FileName;
            SetStatus("M3U loaded. Click CONNECT.");
        }
    }

    /// <summary>
    /// Adds current station to favorites
    /// </summary>
    [RelayCommand]
    private void AddRadioFavorite()
    {
        if (string.IsNullOrWhiteSpace(RadioStreamUrl)) return;

        var name = string.IsNullOrWhiteSpace(RadioStationName) ? "Custom Station" : RadioStationName;
        var station = new RadioStation(Guid.NewGuid(), name, RadioStreamUrl);
        _radioService.AddFavorite(station);
        RefreshRadioFavorites();
        SetStatus($"Added {name} to favorites");
    }

    /// <summary>
    /// Removes a station from favorites
    /// </summary>
    [RelayCommand]
    private void RemoveRadioFavorite(RadioStation? station)
    {
        if (station == null) return;
        _radioService.RemoveFavorite(station.Id);
        RefreshRadioFavorites();
        SetStatus($"Removed {station.Name} from favorites");
    }

    /// <summary>
    /// Connects to a favorite station
    /// </summary>
    [RelayCommand]
    private async Task PlayRadioFavoriteAsync(RadioStation? station)
    {
        if (station == null) return;
        RadioStreamUrl = station.StreamUrl;
        RadioStationName = station.Name;
        await ConnectRadioAsync();
    }

    /// <summary>
    /// Toggles radio panel visibility
    /// </summary>
    [RelayCommand]
    private void ToggleRadio()
    {
        IsRadioVisible = !IsRadioVisible;
        Debug.WriteLine($"[MainViewModel] Radio panel: {(IsRadioVisible ? "visible" : "hidden")}");
    }

    private void RefreshRadioFavorites()
    {
        RadioFavorites.Clear();
        foreach (var station in _radioService.Favorites)
        {
            RadioFavorites.Add(station);
        }
    }

    #endregion

    #region Commands - Window

    /// <summary>
    /// Minimizes the window
    /// </summary>
    [RelayCommand]
    private void Minimize()
    {
        Application.Current.MainWindow.WindowState = WindowState.Minimized;
    }

    /// <summary>
    /// Closes the application
    /// </summary>
    [RelayCommand]
    private void Close()
    {
        Debug.WriteLine("[MainViewModel] Close command executed");
        _audioService.Stop();
        Application.Current.Shutdown();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Handles files dropped onto the window
    /// </summary>
    /// <param name="files">Dropped file paths</param>
    public async Task HandleDroppedFilesAsync(string[] files)
    {
        Debug.WriteLine($"[MainViewModel] Handling {files.Length} dropped files");

        IsBusy = true;
        SetStatus("Adding dropped files...");

        try
        {
            // Separate files and folders
            var audioFiles = new List<string>();
            var folders = new List<string>();

            foreach (var path in files)
            {
                if (Directory.Exists(path))
                {
                    folders.Add(path);
                }
                else if (File.Exists(path) && _audioService.IsFileSupported(path))
                {
                    audioFiles.Add(path);
                }
            }

            // Add audio files
            if (audioFiles.Count > 0)
            {
                await _playlistService.AddFilesAsync(audioFiles);
            }

            // Add folders
            foreach (var folder in folders)
            {
                await _playlistService.AddFolderAsync(folder);
            }

            RefreshPlaylistDisplay();
            
            var totalItems = audioFiles.Count + folders.Count;
            SetStatus($"Added {totalItems} item{(totalItems != 1 ? "s" : "")}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MainViewModel] Drop error: {ex.Message}");
            SetError($"Failed to add dropped files: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Plays a track
    /// </summary>
    private async Task PlayTrackAsync(Track track)
    {
        Debug.WriteLine($"[MainViewModel] Playing track: {track.DisplayName}");

        try
        {
            await _audioService.LoadTrackAsync(track);
            CurrentTrack = track;
            UpdateTrackDisplay(track);
            _uiUpdateTimer.Start();
        }
        catch (Exception ex)
        {
            SetError($"Failed to play: {ex.Message}");
            _logger.LogError(ex, "Failed to play track: {Path}", track.FilePath);
        }
    }

    /// <summary>
    /// Updates the track display information
    /// </summary>
    private void UpdateTrackDisplay(Track track)
    {
        DisplayTitle = track.DisplayName;
        DurationSeconds = track.Duration.TotalSeconds;
        DurationDisplay = FormatTime(track.Duration);
        BitrateDisplay = $"{track.Bitrate} kbps";
        SampleRateDisplay = $"{track.SampleRate / 1000.0:F1} kHz";
        CodecDisplay = track.Codec;
        WindowTitle = $"PulseDeck - {track.DisplayName}";
    }

    /// <summary>
    /// Refreshes the playlist display from the service
    /// </summary>
    private void RefreshPlaylistDisplay()
    {
        PlaylistTracks.Clear();
        int index = 1; // 1-based for display
        foreach (var track in _playlistService.ActivePlaylist.Items)
        {
            track.Index = index++;
            PlaylistTracks.Add(track);
        }

        var total = _playlistService.ActivePlaylist.TotalDuration;
        PlaylistInfo = $"{PlaylistTracks.Count} tracks • {FormatTime(total)}";
    }

    /// <summary>
    /// Formats a TimeSpan as MM:SS or HH:MM:SS
    /// </summary>
    private static string FormatTime(TimeSpan time)
    {
        return time.TotalHours >= 1
            ? time.ToString(@"h\:mm\:ss")
            : time.ToString(@"m\:ss");
    }

    #endregion

    #region Event Handlers

    private void OnPlaybackStateChanged(object? sender, PlaybackStateChangedEventArgs e)
    {
        // Use BeginInvoke to avoid blocking audio thread
        Application.Current?.Dispatcher.BeginInvoke(() =>
        {
            IsPlaying = e.NewStatus == PlaybackStatus.Playing;
            IsPaused = e.NewStatus == PlaybackStatus.Paused;

            if (e.NewStatus == PlaybackStatus.Playing)
            {
                _uiUpdateTimer.Start();
            }
            else if (e.NewStatus == PlaybackStatus.Stopped)
            {
                _uiUpdateTimer.Stop();
            }
        });
    }

    private void OnPositionChanged(object? sender, PositionChangedEventArgs e)
    {
        // Use BeginInvoke to avoid blocking audio thread
        Application.Current?.Dispatcher.BeginInvoke(() =>
        {
            PositionSeconds = e.Position.TotalSeconds;
            PositionDisplay = FormatTime(e.Position);

            if (IsLoopEnabled && LoopAPosition > 0 && LoopBPosition > 0 && !_isLoopSeeking)
            {
                if (PositionSeconds >= LoopBPosition - 0.05)
                {
                    _isLoopSeeking = true;
                    _audioService.Seek(TimeSpan.FromSeconds(LoopAPosition));
                    _isLoopSeeking = false;
                }
            }
        });
    }

    private void OnTrackEnded(object? sender, TrackEndedEventArgs e)
    {
        if (e.WasNaturalEnd)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                Debug.WriteLine("[MainViewModel] Track ended, playing next");
                var nextTrack = _playlistService.NextTrack();
                if (nextTrack != null)
                {
                    _ = PlayTrackAsync(nextTrack);
                }
                else
                {
                    // Playlist finished
                    _uiUpdateTimer.Stop();
                    IsPlaying = false;
                    SetStatus("Playlist finished");
                }
            });
        }
    }

    private void OnFftDataAvailable(object? sender, FftDataEventArgs e)
    {
        // Downsample FFT to 64 bars for visualization - use BeginInvoke to avoid blocking audio thread
        Application.Current?.Dispatcher.BeginInvoke(() =>
        {
            try
            {
                var step = e.FftData.Length / 64;
                float leftSum = 0, rightSum = 0;
                
                for (int i = 0; i < 64; i++)
                {
                    var idx = i * step;
                    if (idx < e.FftData.Length)
                    {
                        FftData[i] = e.FftData[idx];
                        
                        // Calculate VU levels from FFT (left half = low freq, right half = high freq)
                        // This simulates stereo by using frequency distribution
                        if (i < 32)
                            leftSum += e.FftData[idx];
                        else
                            rightSum += e.FftData[idx];
                    }
                }
                
                // Update VU meters (scale to 0-100 range for display height)
                LeftVuLevel = Math.Min(100, leftSum * 150);
                RightVuLevel = Math.Min(100, rightSum * 150);
                
                OnPropertyChanged(nameof(FftData));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MainViewModel] FFT update error: {ex.Message}");
            }
        }, System.Windows.Threading.DispatcherPriority.Background);
    }

    private void OnVolumeChanged(object? sender, VolumeChangedEventArgs e)
    {
        Application.Current?.Dispatcher.BeginInvoke(() =>
        {
            IsMuted = e.IsMuted;
        });
    }

    private void OnAudioError(object? sender, AudioErrorEventArgs e)
    {
        Application.Current?.Dispatcher.Invoke(() =>
        {
            SetError(e.Message);
        });
    }

    private void OnPlaylistChanged(object? sender, PlaylistChangedEventArgs e)
    {
        Application.Current?.Dispatcher.Invoke(() =>
        {
            RefreshPlaylistDisplay();
        });
    }

    private void OnCurrentTrackChanged(object? sender, CurrentTrackChangedEventArgs e)
    {
        Application.Current?.Dispatcher.Invoke(() =>
        {
            SelectedTrackIndex = e.NewIndex;
        });
    }

    private void OnUiUpdateTick(object? sender, EventArgs e)
    {
        // Update position from audio service
        if (_audioService.IsPlaying)
        {
            PositionSeconds = _audioService.Position.TotalSeconds;
            PositionDisplay = FormatTime(_audioService.Position);
        }

        if (IsRadioConnected)
        {
            if (_radioSessionStart == default)
            {
                _radioSessionStart = DateTime.UtcNow;
            }

            var elapsed = DateTime.UtcNow - _radioSessionStart;
            RadioSessionDisplay = elapsed.TotalHours >= 1
                ? elapsed.ToString("h\\:mm\\:ss")
                : elapsed.ToString("m\\:ss");

            var signal = Math.Clamp((LeftVuLevel + RightVuLevel) / 2.0, 0, 100);
            RadioSignalPercent = signal;
            RadioSignalLabel = signal switch
            {
                >= 70 => "Strong",
                >= 35 => "Medium",
                > 0 => "Weak",
                _ => "--"
            };
        }
    }

    private void OnRadioStateChanged(object? sender, RadioStateEventArgs e)
    {
        Application.Current?.Dispatcher.BeginInvoke(() =>
        {
            IsRadioConnected = e.State == RadioState.Playing;
            RadioBufferLevel = _radioService.BufferLevel;

            RadioStatus = e.State switch
            {
                RadioState.Disconnected => "Disconnected",
                RadioState.Connecting => "Connecting...",
                RadioState.Buffering => "Buffering...",
                RadioState.Playing => "Playing",
                RadioState.Error => $"Error: {e.Message}",
                _ => "Unknown"
            };

            if (e.State == RadioState.Playing && _radioService.CurrentStation != null)
            {
                RadioStationName = _radioService.CurrentStation.Name;
                SetStatus($"Radio: {RadioStationName}");
                _radioSessionStart = DateTime.UtcNow;
                IsPlaying = true;
                IsPaused = false;
            }
            else if (e.State == RadioState.Error)
            {
                SetError(e.Message ?? "Radio connection failed");
                _radioSessionStart = default;
                RadioSessionDisplay = "0:00";
            }
            else if (e.State == RadioState.Disconnected)
            {
                _radioSessionStart = default;
                RadioSessionDisplay = "0:00";
                RadioSignalPercent = 0;
                RadioSignalLabel = "--";
            }
        });
    }

    private void OnRadioMetadataReceived(object? sender, RadioMetadataEventArgs e)
    {
        Application.Current?.Dispatcher.BeginInvoke(() =>
        {
            RadioNowPlaying = string.IsNullOrEmpty(e.Artist)
                ? e.Title
                : $"{e.Artist} - {e.Title}";

            Debug.WriteLine($"[MainViewModel] Radio now playing: {RadioNowPlaying}");
        });
    }

    #endregion

    #region Cleanup

    public override void Cleanup()
    {
        Debug.WriteLine("[MainViewModel] Cleaning up...");

        _uiUpdateTimer.Stop();

        // Unsubscribe from events
        _audioService.PlaybackStateChanged -= OnPlaybackStateChanged;
        _audioService.PositionChanged -= OnPositionChanged;
        _audioService.TrackEnded -= OnTrackEnded;
        _audioService.FftDataAvailable -= OnFftDataAvailable;
        _audioService.VolumeChanged -= OnVolumeChanged;
        _audioService.ErrorOccurred -= OnAudioError;

        _playlistService.PlaylistChanged -= OnPlaylistChanged;
        _playlistService.CurrentTrackChanged -= OnCurrentTrackChanged;

        _radioService.StateChanged -= OnRadioStateChanged;
        _radioService.MetadataReceived -= OnRadioMetadataReceived;

        base.Cleanup();
    }

    #endregion
}

/// <summary>
/// Visualizer display modes
/// </summary>
public enum VisualizerMode
{
    Spectrum,
    Oscilloscope
}
