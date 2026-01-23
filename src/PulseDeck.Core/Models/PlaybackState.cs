// ============================================================================
// PulseDeck - Playback State Model
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Represents the current state of audio playback
// ============================================================================

namespace PulseDeck.Core.Models;

/// <summary>
/// Represents the current state of the audio player.
/// Used for state management and UI binding.
/// </summary>
public class PlaybackState
{
    #region Properties

    /// <summary>
    /// Current playback status
    /// </summary>
    public PlaybackStatus Status { get; set; } = PlaybackStatus.Stopped;

    /// <summary>
    /// Currently playing track (null if none)
    /// </summary>
    public Track? CurrentTrack { get; set; }

    /// <summary>
    /// Current playback position
    /// </summary>
    public TimeSpan Position { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Total duration of current track
    /// </summary>
    public TimeSpan Duration { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Current volume level (0.0 to 1.0)
    /// </summary>
    public float Volume { get; set; } = 0.75f;

    /// <summary>
    /// Whether audio is muted
    /// </summary>
    public bool IsMuted { get; set; }

    /// <summary>
    /// Playback speed multiplier (1.0 = normal speed)
    /// </summary>
    public float PlaybackSpeed { get; set; } = 1.0f;

    /// <summary>
    /// Balance between left and right channels (-1.0 to 1.0)
    /// </summary>
    public float Balance { get; set; } = 0.0f;

    /// <summary>
    /// Whether shuffle mode is active
    /// </summary>
    public bool IsShuffleEnabled { get; set; }

    /// <summary>
    /// Current repeat mode
    /// </summary>
    public RepeatMode RepeatMode { get; set; } = RepeatMode.None;

    /// <summary>
    /// Current sample rate in Hz
    /// </summary>
    public int SampleRate { get; set; }

    /// <summary>
    /// Current bitrate in kbps
    /// </summary>
    public int Bitrate { get; set; }

    /// <summary>
    /// Number of audio channels
    /// </summary>
    public int Channels { get; set; }

    #endregion

    #region Computed Properties

    /// <summary>
    /// Whether playback is currently active (playing or paused)
    /// </summary>
    public bool IsActive => Status == PlaybackStatus.Playing || Status == PlaybackStatus.Paused;

    /// <summary>
    /// Whether audio is currently playing
    /// </summary>
    public bool IsPlaying => Status == PlaybackStatus.Playing;

    /// <summary>
    /// Whether audio is currently paused
    /// </summary>
    public bool IsPaused => Status == PlaybackStatus.Paused;

    /// <summary>
    /// Whether audio is stopped
    /// </summary>
    public bool IsStopped => Status == PlaybackStatus.Stopped;

    /// <summary>
    /// Playback progress as percentage (0-100)
    /// </summary>
    public double ProgressPercentage => Duration.TotalSeconds > 0
        ? (Position.TotalSeconds / Duration.TotalSeconds) * 100
        : 0;

    /// <summary>
    /// Formatted position string (MM:SS)
    /// </summary>
    public string PositionString => FormatTimeSpan(Position);

    /// <summary>
    /// Formatted duration string (MM:SS)
    /// </summary>
    public string DurationString => FormatTimeSpan(Duration);

    /// <summary>
    /// Formatted remaining time string (-MM:SS)
    /// </summary>
    public string RemainingString => $"-{FormatTimeSpan(Duration - Position)}";

    /// <summary>
    /// Volume as percentage (0-100)
    /// </summary>
    public int VolumePercentage => (int)(Volume * 100);

    /// <summary>
    /// Effective volume (0 if muted)
    /// </summary>
    public float EffectiveVolume => IsMuted ? 0f : Volume;

    #endregion

    #region Methods

    /// <summary>
    /// Formats a TimeSpan to MM:SS or HH:MM:SS format
    /// </summary>
    private static string FormatTimeSpan(TimeSpan time)
    {
        if (time.TotalHours >= 1)
        {
            return time.ToString(@"h\:mm\:ss");
        }
        return time.ToString(@"m\:ss");
    }

    /// <summary>
    /// Creates a copy of the current state
    /// </summary>
    public PlaybackState Clone()
    {
        return new PlaybackState
        {
            Status = Status,
            CurrentTrack = CurrentTrack,
            Position = Position,
            Duration = Duration,
            Volume = Volume,
            IsMuted = IsMuted,
            PlaybackSpeed = PlaybackSpeed,
            Balance = Balance,
            IsShuffleEnabled = IsShuffleEnabled,
            RepeatMode = RepeatMode,
            SampleRate = SampleRate,
            Bitrate = Bitrate,
            Channels = Channels
        };
    }

    /// <summary>
    /// Resets the state to default values
    /// </summary>
    public void Reset()
    {
        Status = PlaybackStatus.Stopped;
        CurrentTrack = null;
        Position = TimeSpan.Zero;
        Duration = TimeSpan.Zero;
        SampleRate = 0;
        Bitrate = 0;
        Channels = 0;

        // DEBUG: Log state reset
        System.Diagnostics.Debug.WriteLine("[PlaybackState] State reset to defaults");
    }

    /// <summary>
    /// Returns string representation of the state
    /// </summary>
    public override string ToString()
    {
        return $"[PlaybackState] {Status} - {PositionString}/{DurationString} @ {VolumePercentage}%";
    }

    #endregion
}

/// <summary>
/// Enumeration of possible playback statuses
/// </summary>
public enum PlaybackStatus
{
    /// <summary>Audio playback is stopped</summary>
    Stopped,

    /// <summary>Audio is currently playing</summary>
    Playing,

    /// <summary>Audio is paused</summary>
    Paused,

    /// <summary>Audio is buffering/loading</summary>
    Buffering,

    /// <summary>An error occurred during playback</summary>
    Error
}
