// ============================================================================
// PulseDeck - NAudio Audio Service Implementation
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: NAudio-based audio playback engine with FFT visualization
// ============================================================================

using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using Microsoft.Extensions.Logging;
using NAudio.Wave;
using NAudio.Wave.Compression;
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
    private MediaFoundationReader? _streamReader;  // For streaming URLs (legacy)
    private VolumeSampleProvider? _volumeProvider;
    private SampleAggregator? _sampleAggregator;
    private bool _isStreaming;  // True when playing a stream URL
    private double _pitchAdjust;
    
    // HTTP streaming components
    private HttpClient? _httpClient;
    private Stream? _networkStream;
    private BufferedWaveProvider? _bufferedWaveProvider;
    private CancellationTokenSource? _streamCts;
    private IMp3FrameDecompressor? _mp3Decompressor;
    private TaskCompletionSource<bool>? _streamInitTcs;
    private bool _streamInitialized;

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

                BuildFilePlaybackChain();

                // Update state
                _state.Duration = _audioFileReader.TotalTime;
                _state.Position = TimeSpan.Zero;
                _state.SampleRate = _sampleAggregator?.WaveFormat.SampleRate ?? _audioFileReader.WaveFormat.SampleRate;
                _state.Channels = _sampleAggregator?.WaveFormat.Channels ?? _audioFileReader.WaveFormat.Channels;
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
    /// Loads and plays a streaming URL (internet radio)
    /// Uses BufferedWaveProvider for reliable HTTP MP3 streaming
    /// </summary>
    public async Task LoadStreamUrlAsync(string url, string stationName = "Internet Radio", CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL cannot be empty", nameof(url));

        try
        {
            // Stop current playback first
            Stop();

            // Wait a bit for cleanup
            await Task.Delay(100, cancellationToken);

            Debug.WriteLine($"[AudioService] Loading stream URL: {url}");
            _logger.LogInformation("Loading stream URL: {Url}", url);

            _isStreaming = true;
            _streamInitialized = false;
            _streamInitTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            
            // Create a CancellationTokenSource we can cancel on Stop()
            _streamCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var ct = _streamCts.Token;

            // Create HTTP client
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Icy-MetaData", "1");
            _httpClient.Timeout = TimeSpan.FromSeconds(30);

            Debug.WriteLine("[AudioService] Connecting to stream...");
            
            // Get the stream (ResponseHeadersRead for streaming)
            var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            response.EnsureSuccessStatusCode();
            
            Debug.WriteLine($"[AudioService] Connected! Content-Type: {response.Content.Headers.ContentType}");

            var rawStream = await response.Content.ReadAsStreamAsync(ct);
            var metaInt = TryGetIcyMetaInt(response);
            _networkStream = metaInt > 0 ? new IcyStream(rawStream, metaInt) : rawStream;

            // Create a track for display
            _state.CurrentTrack = new Track
            {
                Title = stationName,
                Artist = "Internet Radio",
                FilePath = url,
                Duration = TimeSpan.Zero
            };
            
            _state.Duration = TimeSpan.Zero;
            _state.Position = TimeSpan.Zero;

            // Start the background streaming task
            _ = StreamMp3DataAsync(_networkStream, ct);

            try
            {
                // Wait for stream initialization (first frame decoded)
                await _streamInitTcs.Task.WaitAsync(TimeSpan.FromSeconds(6), ct);

                // Wait for initial buffer before starting playback
                Debug.WriteLine("[AudioService] Buffering...");
                while (_bufferedWaveProvider != null && _bufferedWaveProvider.BufferedDuration.TotalSeconds < 1 && !ct.IsCancellationRequested)
                {
                    await Task.Delay(100, ct);
                }

                Debug.WriteLine($"[AudioService] Buffer ready ({_bufferedWaveProvider?.BufferedDuration.TotalSeconds:F1}s), starting playback...");
                
                // Start playback
                _wavePlayer?.Play();
                UpdatePlaybackStatus(PlaybackStatus.Playing);
                
                Debug.WriteLine($"[AudioService] Stream playing! State: {_wavePlayer?.PlaybackState}");
                _logger.LogInformation("Stream playing: {Url}", url);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                Debug.WriteLine($"[AudioService] MP3 stream init failed, falling back to MediaFoundationReader: {ex.Message}");
                _logger.LogWarning(ex, "MP3 stream init failed; attempting MediaFoundationReader fallback.");

                // Cancel MP3 stream task and clean up
                _streamCts?.Cancel();
                CleanupCurrentPlayback();

                // Fallback to MediaFoundationReader (handles AAC/MP3 if supported)
                SetupMediaFoundationStream(url, stationName);
                Play();
            }
        }
        catch (OperationCanceledException)
        {
            _isStreaming = false;
            Debug.WriteLine("[AudioService] Stream loading cancelled");
        }
        catch (Exception ex)
        {
            _isStreaming = false;
            _logger.LogError(ex, "Failed to load stream URL: {Url}", url);
            RaiseError($"Failed to load stream: {ex.Message}", ex, _state.CurrentTrack);
            throw;
        }
    }

    /// <summary>
    /// Background task that reads MP3 data from the network stream and feeds the buffer
    /// </summary>
    private async Task StreamMp3DataAsync(Stream networkStream, CancellationToken ct)
    {
        IMp3FrameDecompressor? decompressor = null;
        try
        {
            Debug.WriteLine("[AudioService] Starting MP3 stream reader...");
            
            // Read raw MP3 data and decode it
            var readBuffer = new byte[16384];
            
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    // Try to read an MP3 frame
                    var frame = Mp3Frame.LoadFromStream(networkStream);
                    if (frame == null)
                    {
                        // End of stream or error
                        await Task.Delay(100, ct);
                        continue;
                    }

                    // Create decompressor on first frame (to get correct format)
                    if (decompressor == null)
                    {
                        var waveFormat = new Mp3WaveFormat(
                            frame.SampleRate,
                            frame.ChannelMode == ChannelMode.Mono ? 1 : 2,
                            frame.FrameLength,
                            frame.BitRate);
                        decompressor = new AcmMp3FrameDecompressor(waveFormat);
                        _mp3Decompressor = decompressor;

                        var outputFormat = decompressor.OutputFormat;

                        lock (_lockObject)
                        {
                            if (!_streamInitialized)
                            {
                                _bufferedWaveProvider = new BufferedWaveProvider(outputFormat)
                                {
                                    BufferDuration = TimeSpan.FromSeconds(30),
                                    DiscardOnBufferOverflow = true
                                };

                                _sampleAggregator = new SampleAggregator(_bufferedWaveProvider.ToSampleProvider(), FftSize);
                                _sampleAggregator.FftCalculated += OnFftCalculated;
                                _sampleAggregator.PerformFFT = true;

                                _volumeProvider = new VolumeSampleProvider(_sampleAggregator)
                                {
                                    Volume = _isMuted ? 0f : _volume
                                };

                                _wavePlayer = new WaveOutEvent
                                {
                                    DeviceNumber = SelectedOutputDevice?.DeviceId ?? -1
                                };
                                _wavePlayer.PlaybackStopped += OnPlaybackStopped;
                                _wavePlayer.Init(_volumeProvider);

                                _state.SampleRate = outputFormat.SampleRate;
                                _state.Channels = outputFormat.Channels;
                                _state.Bitrate = frame.BitRate;

                                _streamInitialized = true;
                                _streamInitTcs?.TrySetResult(true);
                            }
                        }

                        Debug.WriteLine($"[AudioService] MP3 decoder created: {frame.SampleRate}Hz, {frame.ChannelMode}, {frame.BitRate}kbps");
                    }

                    // Decode the frame
                    int bytesDecoded = decompressor.DecompressFrame(frame, readBuffer, 0);
                    
                    if (bytesDecoded > 0 && _bufferedWaveProvider != null)
                    {
                        // Add decoded audio to buffer
                        _bufferedWaveProvider.AddSamples(readBuffer, 0, bytesDecoded);
                    }
                }
                catch (EndOfStreamException)
                {
                    Debug.WriteLine("[AudioService] End of MP3 stream");
                    break;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[AudioService] Frame read error: {ex.Message}");
                    await Task.Delay(100, ct);
                }
            }
        }
        catch (OperationCanceledException)
        {
            Debug.WriteLine("[AudioService] Stream reader cancelled");
            _streamInitTcs?.TrySetCanceled();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[AudioService] Stream reader error: {ex.Message}");
            _logger.LogError(ex, "Stream reader error");
            _streamInitTcs?.TrySetException(ex);
        }
        finally
        {
            if (decompressor != null)
            {
                decompressor.Dispose();
                if (ReferenceEquals(_mp3Decompressor, decompressor))
                {
                    _mp3Decompressor = null;
                }
            }

            if (!_streamInitialized)
            {
                _streamInitTcs?.TrySetException(new InvalidOperationException("Stream did not provide any decodable audio frames."));
            }
            Debug.WriteLine("[AudioService] Stream reader stopped");
        }
    }

    /// <summary>
    /// Starts or resumes playback
    /// </summary>
    public void Play()
    {
        lock (_lockObject)
        {
            // Check for either file, stream, or buffered provider loaded
            if (_wavePlayer == null || (_audioFileReader == null && _streamReader == null && _bufferedWaveProvider == null))
            {
                Debug.WriteLine("[AudioService] WARNING: Cannot play - no audio loaded");
                _logger.LogWarning("Play called but no audio is loaded");
                return;
            }

            try
            {
                _wavePlayer.Play();
                UpdatePlaybackStatus(PlaybackStatus.Playing);
                
                // Only start position timer for files, not streams
                if (!_isStreaming)
                {
                    StartPositionTimer();
                }

                // DEBUG: Log play
                Debug.WriteLine($"[AudioService] Playback started{(_isStreaming ? " (streaming)" : $" at {Position:mm\\:ss}")}");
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
    /// Sets pitch/tempo adjustment percentage (-50 to +50)
    /// </summary>
    public void SetPitchAdjust(double percent)
    {
        var clamped = Math.Clamp(percent, -50d, 50d);
        if (Math.Abs(_pitchAdjust - clamped) < 0.01)
        {
            return;
        }

        _pitchAdjust = clamped;

        if (_audioFileReader == null || _isStreaming)
        {
            Debug.WriteLine($"[AudioService] Pitch adjust set to {_pitchAdjust:+#;-#;0}% (no file playback active)");
            return;
        }

        Debug.WriteLine($"[AudioService] Pitch adjust set to {_pitchAdjust:+#;-#;0}%");
        lock (_lockObject)
        {
            RebuildFilePlaybackChain();
            if (_sampleAggregator != null)
            {
                _state.SampleRate = _sampleAggregator.WaveFormat.SampleRate;
                _state.Channels = _sampleAggregator.WaveFormat.Channels;
            }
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

    private void BuildFilePlaybackChain()
    {
        CleanupFilePlaybackChain();

        if (_audioFileReader == null)
        {
            return;
        }

        ISampleProvider source = _audioFileReader;

        if (Math.Abs(_pitchAdjust) > 0.01)
        {
            var factor = 1.0 + (_pitchAdjust / 100.0);
            factor = Math.Clamp(factor, 0.5, 1.5);

            var pitchShift = new SmbPitchShiftingSampleProvider(source)
            {
                PitchFactor = (float)factor
            };

            source = pitchShift;
        }

        _sampleAggregator = new SampleAggregator(source, FftSize);
        _sampleAggregator.FftCalculated += OnFftCalculated;
        _sampleAggregator.PerformFFT = true;

        _volumeProvider = new VolumeSampleProvider(_sampleAggregator)
        {
            Volume = _isMuted ? 0f : _volume
        };

        _wavePlayer = new WaveOutEvent
        {
            DeviceNumber = SelectedOutputDevice?.DeviceId ?? -1
        };

        _wavePlayer.PlaybackStopped += OnPlaybackStopped;
        _wavePlayer.Init(_volumeProvider);
    }

    private void CleanupFilePlaybackChain()
    {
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
    }

    private void RebuildFilePlaybackChain()
    {
        if (_audioFileReader == null)
        {
            return;
        }

        var wasPlaying = _wavePlayer?.PlaybackState == NAudio.Wave.PlaybackState.Playing;
        var position = _audioFileReader.CurrentTime;

        try
        {
            _wavePlayer?.Stop();
        }
        catch
        {
            // Ignore stop errors during rebuild
        }

        BuildFilePlaybackChain();

        _audioFileReader.CurrentTime = position;

        if (wasPlaying)
        {
            _wavePlayer?.Play();
            UpdatePlaybackStatus(PlaybackStatus.Playing);
        }
    }

    private void SetupMediaFoundationStream(string url, string stationName)
    {
        lock (_lockObject)
        {
            _isStreaming = true;

            _streamReader = new MediaFoundationReader(url);
            Debug.WriteLine($"[AudioService] MediaFoundation stream opened. Format: {_streamReader.WaveFormat}");

            _sampleAggregator = new SampleAggregator(_streamReader.ToSampleProvider(), FftSize);
            _sampleAggregator.FftCalculated += OnFftCalculated;
            _sampleAggregator.PerformFFT = true;

            _volumeProvider = new VolumeSampleProvider(_sampleAggregator)
            {
                Volume = _isMuted ? 0f : _volume
            };

            _wavePlayer = new WaveOutEvent
            {
                DeviceNumber = SelectedOutputDevice?.DeviceId ?? -1
            };
            _wavePlayer.PlaybackStopped += OnPlaybackStopped;
            _wavePlayer.Init(_volumeProvider);

            _state.CurrentTrack = new Track
            {
                Title = stationName,
                Artist = "Internet Radio",
                FilePath = url,
                Duration = TimeSpan.Zero
            };

            _state.Duration = TimeSpan.Zero;
            _state.Position = TimeSpan.Zero;
            _state.SampleRate = _streamReader.WaveFormat.SampleRate;
            _state.Channels = _streamReader.WaveFormat.Channels;
            _state.Bitrate = 128;
        }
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

    private static int TryGetIcyMetaInt(HttpResponseMessage response)
    {
        if (response.Headers.TryGetValues("icy-metaint", out var values))
        {
            var value = values.FirstOrDefault();
            if (int.TryParse(value, out var metaInt))
            {
                return metaInt;
            }
        }

        return 0;
    }

    /// <summary>
    /// Cleans up current playback resources
    /// </summary>
    private void CleanupCurrentPlayback()
    {
        // Cancel streaming first
        if (_streamCts != null)
        {
            _streamCts.Cancel();
            _streamCts.Dispose();
            _streamCts = null;
        }

        _streamInitTcs = null;
        _streamInitialized = false;

        // Cleanup in order
        CleanupFilePlaybackChain();

        if (_audioFileReader != null)
        {
            _audioFileReader.Dispose();
            _audioFileReader = null;
        }

        if (_streamReader != null)
        {
            _streamReader.Dispose();
            _streamReader = null;
        }
        
        // Clean up HTTP streaming resources
        _bufferedWaveProvider = null;

        if (_mp3Decompressor != null)
        {
            _mp3Decompressor.Dispose();
            _mp3Decompressor = null;
        }
        
        if (_networkStream != null)
        {
            _networkStream.Dispose();
            _networkStream = null;
        }
        
        if (_httpClient != null)
        {
            _httpClient.Dispose();
            _httpClient = null;
        }
        
        _isStreaming = false;

        // DEBUG: Log cleanup
        Debug.WriteLine("[AudioService] Playback resources cleaned up");
    }

    private sealed class IcyStream : Stream
    {
        private readonly Stream _source;
        private readonly int _metaInt;
        private int _bytesUntilMeta;

        public IcyStream(Stream source, int metaInt)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _metaInt = metaInt;
            _bytesUntilMeta = metaInt;
        }

        public override bool CanRead => _source.CanRead;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_metaInt <= 0)
            {
                return _source.Read(buffer, offset, count);
            }

            int totalRead = 0;
            while (totalRead < count)
            {
                if (_bytesUntilMeta == 0)
                {
                    int metaLen = _source.ReadByte();
                    if (metaLen < 0)
                    {
                        break;
                    }

                    int bytesToSkip = metaLen * 16;
                    if (bytesToSkip > 0)
                    {
                        SkipMetadata(bytesToSkip);
                    }

                    _bytesUntilMeta = _metaInt;
                    continue;
                }

                int toRead = Math.Min(count - totalRead, _bytesUntilMeta);
                int read = _source.Read(buffer, offset + totalRead, toRead);
                if (read <= 0)
                {
                    break;
                }

                totalRead += read;
                _bytesUntilMeta -= read;
            }

            return totalRead;
        }

        private void SkipMetadata(int count)
        {
            var skipBuffer = new byte[Math.Min(1024, count)];
            int remaining = count;
            while (remaining > 0)
            {
                int toRead = Math.Min(skipBuffer.Length, remaining);
                int read = _source.Read(skipBuffer, 0, toRead);
                if (read <= 0)
                {
                    break;
                }

                remaining -= read;
            }
        }

        public override void Flush() => _source.Flush();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _source.Dispose();
            }

            base.Dispose(disposing);
        }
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
