namespace PulseDeck.Core.Models;

/// <summary>
/// Represents an internet radio station with streaming info and metadata.
/// </summary>
public record RadioStation(
    Guid Id,
    string Name,
    string StreamUrl,
    string Genre = "",
    int Bitrate = 0,
    bool IsFavorite = false)
{
    public string CurrentTitle { get; set; } = "";
    public string CurrentArtist { get; set; } = "";

    public string NowPlaying => string.IsNullOrEmpty(CurrentArtist)
        ? CurrentTitle
        : $"{CurrentArtist} - {CurrentTitle}";
}

/// <summary>
/// Radio connection state.
/// </summary>
public enum RadioState
{
    Disconnected,
    Connecting,
    Buffering,
    Playing,
    Error
}

/// <summary>
/// Event args for radio state changes.
/// </summary>
public class RadioStateEventArgs : EventArgs
{
    public RadioState State { get; }
    public string? Message { get; }

    public RadioStateEventArgs(RadioState state, string? message = null)
    {
        State = state;
        Message = message;
    }
}

/// <summary>
/// Event args for ICY metadata updates.
/// </summary>
public class RadioMetadataEventArgs : EventArgs
{
    public string Title { get; }
    public string Artist { get; }
    public string RawMetadata { get; }

    public RadioMetadataEventArgs(string title, string artist = "", string raw = "")
    {
        Title = title;
        Artist = artist;
        RawMetadata = raw;
    }
}
