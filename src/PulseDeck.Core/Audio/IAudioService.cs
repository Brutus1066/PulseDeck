// ============================================================================
// PulseDeck - Audio Service Interface
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Contract for audio playback operations
// ============================================================================

using PulseDeck.Core.Models;

namespace PulseDeck.Core.Audio;

/// <summary>
/// Contract for the audio playback service.
/// Provides all methods needed for audio control and status.
/// </summary>
public interface IAudioService : IDisposable
{
    #region Events

    /// <summary>
    /// Raised when playback state changes (play/pause/stop)
    /// </summary>
    event EventHandler<PlaybackStateChangedEventArgs>? PlaybackStateChanged;

    /// <summary>
    /// Raised when playback position changes (for UI updates)
    /// </summary>
    event EventHandler<PositionChangedEventArgs>? PositionChanged;

    /// <summary>
    /// Raised when a track finishes playing
    /// </summary>
    event EventHandler<TrackEndedEventArgs>? TrackEnded;

    /// <summary>
    /// Raised when FFT data is available for visualization
    /// </summary>
    event EventHandler<FftDataEventArgs>? FftDataAvailable;

    /// <summary>
    /// Raised when an error occurs during playback
    /// </summary>
    event EventHandler<AudioErrorEventArgs>? ErrorOccurred;

    /// <summary>
    /// Raised when volume changes
    /// </summary>
    event EventHandler<VolumeChangedEventArgs>? VolumeChanged;

    #endregion

    #region Properties

    /// <summary>
    /// Current playback state
    /// </summary>
    PlaybackState CurrentState { get; }

    /// <summary>
    /// Whether audio is currently playing
    /// </summary>
    bool IsPlaying { get; }

    /// <summary>
    /// Whether audio is paused
    /// </summary>
    bool IsPaused { get; }

    /// <summary>
    /// Current volume (0.0 to 1.0)
    /// </summary>
    float Volume { get; set; }

    /// <summary>
    /// Whether audio is muted
    /// </summary>
    bool IsMuted { get; set; }

    /// <summary>
    /// Current playback position
    /// </summary>
    TimeSpan Position { get; set; }

    /// <summary>
    /// Total duration of current track
    /// </summary>
    TimeSpan Duration { get; }

    /// <summary>
    /// Currently loaded track
    /// </summary>
    Track? CurrentTrack { get; }

    /// <summary>
    /// List of available audio output devices
    /// </summary>
    IReadOnlyList<AudioDevice> OutputDevices { get; }

    /// <summary>
    /// Currently selected output device
    /// </summary>
    AudioDevice? SelectedOutputDevice { get; set; }

    #endregion

    #region Playback Control Methods

    /// <summary>
    /// Loads and optionally starts playing a track
    /// </summary>
    /// <param name="track">Track to load</param>
    /// <param name="autoPlay">Whether to start playing immediately</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task LoadTrackAsync(Track track, bool autoPlay = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads and optionally starts playing a file
    /// </summary>
    /// <param name="filePath">Path to audio file</param>
    /// <param name="autoPlay">Whether to start playing immediately</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task LoadFileAsync(string filePath, bool autoPlay = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads and plays a streaming URL (internet radio)
    /// </summary>
    /// <param name="url">Stream URL (HTTP/HTTPS)</param>
    /// <param name="stationName">Display name for the station</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task LoadStreamUrlAsync(string url, string stationName = "Internet Radio", CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts or resumes playback
    /// </summary>
    void Play();

    /// <summary>
    /// Pauses playback
    /// </summary>
    void Pause();

    /// <summary>
    /// Stops playback and resets position
    /// </summary>
    void Stop();

    /// <summary>
    /// Toggles between play and pause
    /// </summary>
    void TogglePlayPause();

    /// <summary>
    /// Sets pitch/tempo adjustment percentage (-50 to +50)
    /// </summary>
    /// <param name="percent">Pitch adjustment percentage</param>
    void SetPitchAdjust(double percent);

    /// <summary>
    /// Seeks to a specific position
    /// </summary>
    /// <param name="position">Target position</param>
    void Seek(TimeSpan position);

    /// <summary>
    /// Seeks to a percentage of the track
    /// </summary>
    /// <param name="percentage">Target percentage (0-100)</param>
    void SeekToPercentage(double percentage);

    /// <summary>
    /// Skips forward by a specified amount
    /// </summary>
    /// <param name="amount">Amount to skip</param>
    void SkipForward(TimeSpan amount);

    /// <summary>
    /// Skips backward by a specified amount
    /// </summary>
    /// <param name="amount">Amount to skip</param>
    void SkipBackward(TimeSpan amount);

    #endregion

    #region Volume Control Methods

    /// <summary>
    /// Increases volume by a specified amount
    /// </summary>
    /// <param name="amount">Amount to increase (0.0 to 1.0)</param>
    void IncreaseVolume(float amount = 0.05f);

    /// <summary>
    /// Decreases volume by a specified amount
    /// </summary>
    /// <param name="amount">Amount to decrease (0.0 to 1.0)</param>
    void DecreaseVolume(float amount = 0.05f);

    /// <summary>
    /// Toggles mute state
    /// </summary>
    void ToggleMute();

    #endregion

    #region Utility Methods

    /// <summary>
    /// Refreshes the list of available output devices
    /// </summary>
    void RefreshOutputDevices();

    /// <summary>
    /// Gets the supported file extensions
    /// </summary>
    IReadOnlyList<string> GetSupportedExtensions();

    /// <summary>
    /// Checks if a file is a supported audio format
    /// </summary>
    /// <param name="filePath">Path to check</param>
    bool IsFileSupported(string filePath);

    #endregion
}

#region Event Args Classes

/// <summary>
/// Event args for playback state changes
/// </summary>
public class PlaybackStateChangedEventArgs : EventArgs
{
    public PlaybackStatus PreviousStatus { get; init; }
    public PlaybackStatus NewStatus { get; init; }
    public Track? CurrentTrack { get; init; }
}

/// <summary>
/// Event args for position changes
/// </summary>
public class PositionChangedEventArgs : EventArgs
{
    public TimeSpan Position { get; init; }
    public TimeSpan Duration { get; init; }
    public double Percentage { get; init; }
}

/// <summary>
/// Event args for track ended
/// </summary>
public class TrackEndedEventArgs : EventArgs
{
    public Track? Track { get; init; }
    public bool WasNaturalEnd { get; init; }
}

/// <summary>
/// Event args for FFT data
/// </summary>
public class FftDataEventArgs : EventArgs
{
    public float[] FftData { get; init; } = Array.Empty<float>();
    public int SampleRate { get; init; }
}

/// <summary>
/// Event args for audio errors
/// </summary>
public class AudioErrorEventArgs : EventArgs
{
    public string Message { get; init; } = string.Empty;
    public Exception? Exception { get; init; }
    public Track? Track { get; init; }
}

/// <summary>
/// Event args for volume changes
/// </summary>
public class VolumeChangedEventArgs : EventArgs
{
    public float Volume { get; init; }
    public bool IsMuted { get; init; }
}

#endregion

/// <summary>
/// Represents an audio output device
/// </summary>
public class AudioDevice
{
    /// <summary>
    /// Device identifier
    /// </summary>
    public int DeviceId { get; init; }

    /// <summary>
    /// Friendly name of the device
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Whether this is the system default device
    /// </summary>
    public bool IsDefault { get; init; }

    /// <summary>
    /// Number of output channels
    /// </summary>
    public int Channels { get; init; }

    public override string ToString() => Name;
}
