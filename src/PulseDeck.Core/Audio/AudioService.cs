// ============================================================================
// PulseDeck - NAudio Audio Service Implementation
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: NAudio-based audio playback engine with FFT visualization
// ============================================================================

using System.Diagnostics;
using Microsoft.Extensions.Logging;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using PulseDeck.Core.Models;

// Alias to avoid ambiguity with NAudio.Wave.PlaybackState
using PlaybackStateModel = PulseDeck.Core.Models.PlaybackState;

namespace PulseDeck.Core.Audio;

/// <summary>
/// NAudio-based implementation of the audio service.
/// Handles audio playback, FFT analysis, and device management.
/// </summary>
public class AudioService : IAudioService
{
    #region Constants

    // Supported audio file extensions
    private static readonly string[] SupportedExtensions = 
    { 
        ".mp3", ".wav", ".flac", ".ogg", ".wma", ".aac", ".m4a", ".aiff" 
    };

    // FFT size for visualization (power of 2)
    private const int FftSize = 1024;

    // Position update interval in milliseconds
    private const int PositionUpdateInterval = 100;

    #endregion

    #region Fields

    private readonly ILogger<AudioService> _logger;
    private readonly object _lockObject = new();
    private readonly PlaybackStateModel _state = new();
    private readonly List<AudioDevice> _outputDevices = new();
    private readonly float[] _fftBuffer = new float[FftSize];

    // NAudio components
    private IWavePlayer? _wavePlayer;
    private AudioFileReader? _audioFileReader;
    private VolumeSampleProvider? _volumeProvider;
    private SampleAggregator? _sampleAggregator;

    // Timers and state tracking
    private System.Threading.Timer? _positionTimer;
    private float _volume = 0.75f;
    private float _volumeBeforeMute = 0.75f;
    private bool _isMuted;
    private bool _isDisposed;

    #endregion

    #region Events

    public event EventHandler<PlaybackStateChangedEventArgs>? PlaybackStateChanged;
    public event EventHandler<PositionChangedEventArgs>? PositionChanged;
    public event EventHandler<TrackEndedEventArgs>? TrackEnded;
    public event EventHandler<FftDataEventArgs>? FftDataAvailable;
    public event EventHandler<AudioErrorEventArgs>? ErrorOccurred;
    public event EventHandler<VolumeChangedEventArgs>? VolumeChanged;

    #endregion

    #region Properties

    public PlaybackStateModel CurrentState => _state;
    public bool IsPlaying => _state.Status == PlaybackStatus.Playing;
    public bool IsPaused => _state.Status == PlaybackStatus.Paused;
    public Track? CurrentTrack => _state.CurrentTrack;
    public IReadOnlyList<AudioDevice> OutputDevices => _outputDevices.AsReadOnly();
    public AudioDevice? SelectedOutputDevice { get; set; }

    /// <summary>
    /// Gets or sets the volume (0.0 to 1.0)
    /// </summary>
    public float Volume
    {
        get => _volume;
        set
        {
            // Clamp value between 0 and 1
            _volume = Math.Clamp(value, 0f, 1f);
            
            // Apply to volume provider if available
            if (_volumeProvider != null)
            {
                _volumeProvider.Volume = _isMuted ? 0f : _volume;
            }

            // Update state
            _state.Volume = _volume;
            
            // DEBUG: Log volume change
            Debug.WriteLine($"[AudioService] Volume set to: {_volume:P0}");

            // Raise event
            RaiseVolumeChanged();
        }
    }

    /// <summary>
    /// Gets or sets mute state
    /// </summary>
    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            _isMuted = value;
            _state.IsMuted = value;

            // Apply to volume provider
            if (_volumeProvider != null)
            {
                _volumeProvider.Volume = _isMuted ? 0f : _volume;
            }

            // DEBUG: Log mute change
            Debug.WriteLine($"[AudioService] Mute: {_isMuted}");

            // Raise event
            RaiseVolumeChanged();
        }
    }

    /// <summary>
    /// Gets or sets the current playback position
    /// </summary>
    public TimeSpan Position
    {
        get
        {
            lock (_lockObject)
            {
                return _audioFileReader?.CurrentTime ?? TimeSpan.Zero;
            }
        }
        set
        {
            Seek(value);
        }
    }

    /// <summary>
    /// Gets the total duration of the current track
    /// </summary>
    public TimeSpan Duration
    {
        get
        {
            lock (_lockObject)
            {
                return _audioFileReader?.TotalTime ?? TimeSpan.Zero;
            }
        }
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new AudioService instance
    /// </summary>
    /// <param name="logger">Logger for diagnostics</param>
    public AudioService(ILogger<AudioService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Initialize output devices
        RefreshOutputDevices();

        // DEBUG: Log initialization
        Debug.WriteLine("[AudioService] AudioService initialized");
        _logger.LogInformation("AudioService initialized with {DeviceCount} output devices", _outputDevices.Count);
    }

    #endregion

    #region Playback Control Methods

    /// <summary>
    /// Loads a track and optionally starts playback
    /// </summary>
    public async Task LoadTrackAsync(Track track, bool autoPlay = true, CancellationToken cancellationToken = default)
    {
        if (track == null) throw new ArgumentNullException(nameof(track));

        // DEBUG: Log track loading
        Debug.WriteLine($"[AudioService] Loading track: {track.DisplayName}");
        _logger.LogInformation("Loading track: {Title} from {Path}", track.Title, track.FilePath);

        await LoadFileAsync(track.FilePath, autoPlay, cancellationToken);
        _state.CurrentTrack = track;
    }

    /// <summary>
    /// Loads an audio file and optionally starts playback
    /// </summary>
    public async Task LoadFileAsync(string filePath, bool autoPlay = true, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty", nameof(filePath));

        if (!File.Exists(filePath))
        {
            var error = $"Audio file not found: {filePath}";
            _logger.LogError(error);
            RaiseError(error, null, _state.CurrentTrack);
            throw new FileNotFoundException(error, filePath);
        }

        try
        {
            // Stop current playback first
            Stop();

            // Wait a bit for cleanup (run on thread pool to avoid blocking)
            await Task.Run(() => Task.Delay(50, cancellationToken), cancellationToken);

            lock (_lockObject)
            {
                // DEBUG: Log file loading
                Debug.WriteLine($"[AudioService] Opening file: {filePath}");

                // Create audio file reader based on extension
                _audioFileReader = new AudioFileReader(filePath);

                // Create sample aggregator for FFT
                _sampleAggregator = new SampleAggregator(_audioFileReader, FftSize);
                _sampleAggregator.FftCalculated += OnFftCalculated;
                _sampleAggregator.PerformFFT = true;

                // Create volume provider
                _volumeProvider = new VolumeSampleProvider(_sampleAggregator)
                {
                    Volume = _isMuted ? 0f : _volume
                };

                // Create wave player
                _wavePlayer = new WaveOutEvent
                {
                    DeviceNumber = SelectedOutputDevice?.DeviceId ?? -1 // -1 = default
                };

                // Subscribe to events
                _wavePlayer.PlaybackStopped += OnPlaybackStopped;

                // Initialize player
                _wavePlayer.Init(_volumeProvider);

                // Update state
                _state.Duration = _audioFileReader.TotalTime;
                _state.Position = TimeSpan.Zero;
                _state.SampleRate = _audioFileReader.WaveFormat.SampleRate;
                _state.Channels = _audioFileReader.WaveFormat.Channels;
                _state.Bitrate = (int)(_audioFileReader.Length * 8 / _audioFileReader.TotalTime.TotalSeconds / 1000);

                // If no track set, create one from file
                if (_state.CurrentTrack == null)
                {
                    _state.CurrentTrack = Track.FromFilePath(filePath);
                    _state.CurrentTrack.Duration = _audioFileReader.TotalTime;
                }

                // DEBUG: Log successful load
                Debug.WriteLine($"[AudioService] File loaded: {_audioFileReader.TotalTime:mm\\:ss}, {_state.SampleRate}Hz, {_state.Channels}ch");
                _logger.LogInformation("Loaded audio: Duration={Duration}, SampleRate={SampleRate}, Channels={Channels}",
                    _audioFileReader.TotalTime, _state.SampleRate, _state.Channels);
            }

            // Start playback if requested
            if (autoPlay)
            {
                Play();
            }
            else
            {
                UpdatePlaybackStatus(PlaybackStatus.Stopped);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load audio file: {Path}", filePath);
            RaiseError($"Failed to load file: {ex.Message}", ex, _state.CurrentTrack);
            throw;
        }
    }

    /// <summary>
    /// Starts or resumes playback
    /// </summary>
    public void Play()
    {
        lock (_lockObject)
        {
            if (_wavePlayer == null || _audioFileReader == null)
            {
                Debug.WriteLine("[AudioService] WARNING: Cannot play - no audio loaded");
                _logger.LogWarning("Play called but no audio is loaded");
                return;
            }

            try
            {
                _wavePlayer.Play();
                UpdatePlaybackStatus(PlaybackStatus.Playing);
                StartPositionTimer();

                // DEBUG: Log play
                Debug.WriteLine($"[AudioService] Playback started at {Position:mm\\:ss}");
                _logger.LogInformation("Playback started");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start playback");
                RaiseError($"Playback failed: {ex.Message}", ex, _state.CurrentTrack);
            }
        }
    }

    /// <summary>
    /// Pauses playback
    /// </summary>
    public void Pause()
    {
        lock (_lockObject)
        {
            if (_wavePlayer == null) return;

            try
            {
                _wavePlayer.Pause();
                UpdatePlaybackStatus(PlaybackStatus.Paused);
                StopPositionTimer();

                // DEBUG: Log pause
                Debug.WriteLine($"[AudioService] Playback paused at {Position:mm\\:ss}");
                _logger.LogInformation("Playback paused at {Position}", Position);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to pause playback");
            }
        }
    }

    /// <summary>
    /// Stops playback and resets position
    /// </summary>
    public void Stop()
    {
        lock (_lockObject)
        {
            StopPositionTimer();

            if (_wavePlayer != null)
            {
                try
                {
                    _wavePlayer.Stop();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[AudioService] WARNING: Error stopping playback: {ex.Message}");
                }
            }

            // Reset position
            if (_audioFileReader != null)
            {
                try
                {
                    _audioFileReader.Position = 0;
                }
                catch { /* Ignore seek errors on stop */ }
            }

            // Cleanup resources
            CleanupCurrentPlayback();

            // Update state
            _state.Position = TimeSpan.Zero;
            UpdatePlaybackStatus(PlaybackStatus.Stopped);

            // DEBUG: Log stop
            Debug.WriteLine("[AudioService] Playback stopped");
            _logger.LogInformation("Playback stopped");
        }
    }

    /// <summary>
    /// Toggles between play and pause
    /// </summary>
    public void TogglePlayPause()
    {
        if (IsPlaying)
        {
            Pause();
        }
        else
        {
            Play();
        }
    }

    /// <summary>
    /// Seeks to a specific position
    /// </summary>
    public void Seek(TimeSpan position)
    {
        lock (_lockObject)
        {
            if (_audioFileReader == null) return;

            try
            {
                // Clamp position to valid range
                var targetPosition = TimeSpan.FromSeconds(
                    Math.Clamp(position.TotalSeconds, 0, _audioFileReader.TotalTime.TotalSeconds));

                _audioFileReader.CurrentTime = targetPosition;
                _state.Position = targetPosition;

                // Raise position changed event
                RaisePositionChanged();

                // DEBUG: Log seek
                Debug.WriteLine($"[AudioService] Seeked to {targetPosition:mm\\:ss}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to seek to position {Position}", position);
            }
        }
    }

    /// <summary>
    /// Seeks to a percentage of the track
    /// </summary>
    public void SeekToPercentage(double percentage)
    {
        if (_audioFileReader == null) return;

        var targetPosition = TimeSpan.FromSeconds(
            (_audioFileReader.TotalTime.TotalSeconds * Math.Clamp(percentage, 0, 100)) / 100);

        Seek(targetPosition);
    }

    /// <summary>
    /// Skips forward by a specified amount
    /// </summary>
    public void SkipForward(TimeSpan amount)
    {
        Seek(Position + amount);
    }

    /// <summary>
    /// Skips backward by a specified amount
    /// </summary>
    public void SkipBackward(TimeSpan amount)
    {
        Seek(Position - amount);
    }

    #endregion

    #region Volume Control Methods

    /// <summary>
    /// Increases volume by a specified amount
    /// </summary>
    public void IncreaseVolume(float amount = 0.05f)
    {
        Volume = Math.Min(1f, Volume + amount);
    }

    /// <summary>
    /// Decreases volume by a specified amount
    /// </summary>
    public void DecreaseVolume(float amount = 0.05f)
    {
        Volume = Math.Max(0f, Volume - amount);
    }

    /// <summary>
    /// Toggles mute state
    /// </summary>
    public void ToggleMute()
    {
        if (_isMuted)
        {
            _volume = _volumeBeforeMute;
            IsMuted = false;
        }
        else
        {
            _volumeBeforeMute = _volume;
            IsMuted = true;
        }
    }

    #endregion

    #region Utility Methods

    /// <summary>
    /// Refreshes the list of available output devices
    /// </summary>
    public void RefreshOutputDevices()
    {
        _outputDevices.Clear();

        for (int i = -1; i < WaveOut.DeviceCount; i++)
        {
            try
            {
                var caps = WaveOut.GetCapabilities(i);
                _outputDevices.Add(new AudioDevice
                {
                    DeviceId = i,
                    Name = i == -1 ? "Default Device" : caps.ProductName,
                    IsDefault = i == -1,
                    Channels = caps.Channels
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AudioService] WARNING: Could not get device {i} capabilities: {ex.Message}");
            }
        }

        // Set default device if none selected
        if (SelectedOutputDevice == null && _outputDevices.Count > 0)
        {
            SelectedOutputDevice = _outputDevices[0];
        }

        // DEBUG: Log devices
        Debug.WriteLine($"[AudioService] Found {_outputDevices.Count} output devices");
        _logger.LogInformation("Refreshed output devices: {Count} found", _outputDevices.Count);
    }

    /// <summary>
    /// Gets the supported file extensions
    /// </summary>
    public IReadOnlyList<string> GetSupportedExtensions()
    {
        return SupportedExtensions;
    }

    /// <summary>
    /// Checks if a file is a supported audio format
    /// </summary>
    public bool IsFileSupported(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return false;

        var extension = Path.GetExtension(filePath)?.ToLowerInvariant();
        return !string.IsNullOrEmpty(extension) && 
               SupportedExtensions.Contains(extension);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Updates the playback status and raises events
    /// </summary>
    private void UpdatePlaybackStatus(PlaybackStatus newStatus)
    {
        var previousStatus = _state.Status;
        _state.Status = newStatus;

        // Raise event
        PlaybackStateChanged?.Invoke(this, new PlaybackStateChangedEventArgs
        {
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            CurrentTrack = _state.CurrentTrack
        });
    }

    /// <summary>
    /// Starts the position update timer
    /// </summary>
    private void StartPositionTimer()
    {
        _positionTimer?.Dispose();
        _positionTimer = new System.Threading.Timer(
            OnPositionTimerTick,
            null,
            0,
            PositionUpdateInterval);
    }

    /// <summary>
    /// Stops the position update timer
    /// </summary>
    private void StopPositionTimer()
    {
        _positionTimer?.Dispose();
        _positionTimer = null;
    }

    /// <summary>
    /// Position timer callback
    /// </summary>
    private void OnPositionTimerTick(object? state)
    {
        if (!IsPlaying) return;

        lock (_lockObject)
        {
            if (_audioFileReader != null)
            {
                _state.Position = _audioFileReader.CurrentTime;
                RaisePositionChanged();
            }
        }
    }

    /// <summary>
    /// Raises the position changed event
    /// </summary>
    private void RaisePositionChanged()
    {
        PositionChanged?.Invoke(this, new PositionChangedEventArgs
        {
            Position = _state.Position,
            Duration = _state.Duration,
            Percentage = _state.ProgressPercentage
        });
    }

    /// <summary>
    /// Raises the volume changed event
    /// </summary>
    private void RaiseVolumeChanged()
    {
        VolumeChanged?.Invoke(this, new VolumeChangedEventArgs
        {
            Volume = _volume,
            IsMuted = _isMuted
        });
    }

    /// <summary>
    /// Raises an error event
    /// </summary>
    private void RaiseError(string message, Exception? exception, Track? track)
    {
        ErrorOccurred?.Invoke(this, new AudioErrorEventArgs
        {
            Message = message,
            Exception = exception,
            Track = track
        });
    }

    /// <summary>
    /// Handles playback stopped event from NAudio
    /// </summary>
    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        // Check if this was a natural end (reached end of track)
        bool wasNaturalEnd = false;
        
        lock (_lockObject)
        {
            if (_audioFileReader != null)
            {
                wasNaturalEnd = _audioFileReader.Position >= _audioFileReader.Length;
            }
        }

        if (wasNaturalEnd)
        {
            // DEBUG: Log track end
            Debug.WriteLine("[AudioService] Track ended naturally");
            _logger.LogInformation("Track ended: {Title}", _state.CurrentTrack?.Title);

            TrackEnded?.Invoke(this, new TrackEndedEventArgs
            {
                Track = _state.CurrentTrack,
                WasNaturalEnd = true
            });
        }

        // Handle any playback errors
        if (e.Exception != null)
        {
            _logger.LogError(e.Exception, "Playback stopped with error");
            RaiseError($"Playback error: {e.Exception.Message}", e.Exception, _state.CurrentTrack);
        }
    }

    /// <summary>
    /// Handles FFT data from sample aggregator
    /// </summary>
    private void OnFftCalculated(object? sender, FftEventArgs e)
    {
        // Copy FFT data
        for (int i = 0; i < Math.Min(_fftBuffer.Length, e.Result.Length); i++)
        {
            // Convert complex number to magnitude
            var complex = e.Result[i];
            _fftBuffer[i] = (float)Math.Sqrt(complex.X * complex.X + complex.Y * complex.Y);
        }

        // Raise event
        FftDataAvailable?.Invoke(this, new FftDataEventArgs
        {
            FftData = _fftBuffer.ToArray(),
            SampleRate = _state.SampleRate
        });
    }

    /// <summary>
    /// Cleans up current playback resources
    /// </summary>
    private void CleanupCurrentPlayback()
    {
        // Cleanup in order
        if (_sampleAggregator != null)
        {
            _sampleAggregator.FftCalculated -= OnFftCalculated;
            _sampleAggregator = null;
        }

        _volumeProvider = null;

        if (_wavePlayer != null)
        {
            _wavePlayer.PlaybackStopped -= OnPlaybackStopped;
            _wavePlayer.Dispose();
            _wavePlayer = null;
        }

        if (_audioFileReader != null)
        {
            _audioFileReader.Dispose();
            _audioFileReader = null;
        }

        // DEBUG: Log cleanup
        Debug.WriteLine("[AudioService] Playback resources cleaned up");
    }

    #endregion

    #region IDisposable

    /// <summary>
    /// Disposes of all resources
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed) return;

        Debug.WriteLine("[AudioService] Disposing AudioService");
        _logger.LogInformation("Disposing AudioService");

        Stop();
        StopPositionTimer();
        CleanupCurrentPlayback();

        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    #endregion
}
