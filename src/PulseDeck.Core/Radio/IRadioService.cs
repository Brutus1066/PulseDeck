using PulseDeck.Core.Models;

namespace PulseDeck.Core.Radio;

/// <summary>
/// Interface for internet radio streaming service.
/// Supports Icecast/Shoutcast/SAM Broadcaster compatible HTTP streams.
/// </summary>
public interface IRadioService : IDisposable
{
    /// <summary>Fired when radio connection state changes.</summary>
    event EventHandler<RadioStateEventArgs>? StateChanged;

    /// <summary>Fired when ICY metadata (now playing) is received.</summary>
    event EventHandler<RadioMetadataEventArgs>? MetadataReceived;

    /// <summary>Current connection state.</summary>
    RadioState State { get; }

    /// <summary>Currently connected station (null if disconnected).</summary>
    RadioStation? CurrentStation { get; }

    /// <summary>Stream buffer level 0-100.</summary>
    int BufferLevel { get; }

    /// <summary>Current volume 0.0-1.0.</summary>
    float Volume { get; set; }

    /// <summary>User's favorite stations.</summary>
    IReadOnlyList<RadioStation> Favorites { get; }

    /// <summary>Connect to an internet radio stream URL.</summary>
    Task ConnectAsync(string url, CancellationToken ct = default);

    /// <summary>Connect to a saved station.</summary>
    Task ConnectAsync(RadioStation station, CancellationToken ct = default);

    /// <summary>Disconnect from current stream.</summary>
    void Disconnect();

    /// <summary>Add station to favorites.</summary>
    void AddFavorite(RadioStation station);

    /// <summary>Remove station from favorites by ID.</summary>
    void RemoveFavorite(Guid id);

    /// <summary>Save favorites list to JSON file.</summary>
    Task SaveFavoritesAsync(string path);

    /// <summary>Load favorites list from JSON file.</summary>
    Task LoadFavoritesAsync(string path);
}
