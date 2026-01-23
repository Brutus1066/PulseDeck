// ============================================================================
// PulseDeck - Playlist Model
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Represents a collection of tracks with ordering and metadata
// ============================================================================

namespace PulseDeck.Core.Models;

/// <summary>
/// Represents a playlist containing an ordered collection of tracks.
/// Supports M3U/PLS export and various playlist operations.
/// </summary>
public class Playlist
{
    #region Fields

    private readonly List<Track> _items = new();
    private int _currentIndex = -1;

    #endregion

    #region Properties

    /// <summary>
    /// Unique identifier for this playlist
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Display name of the playlist
    /// </summary>
    public string Name { get; set; } = "Untitled Playlist";

    /// <summary>
    /// Optional description of the playlist
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// When this playlist was created
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When this playlist was last modified
    /// </summary>
    public DateTime LastModified { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Read-only access to the track list
    /// </summary>
    public IReadOnlyList<Track> Items => _items.AsReadOnly();

    /// <summary>
    /// Current track index for playback (-1 if none selected)
    /// </summary>
    public int CurrentIndex
    {
        get => _currentIndex;
        set
        {
            if (value >= -1 && value < _items.Count)
            {
                _currentIndex = value;
                // DEBUG: Log index change
                System.Diagnostics.Debug.WriteLine($"[Playlist] Current index set to: {_currentIndex}");
            }
        }
    }

    /// <summary>
    /// Currently selected track based on index
    /// </summary>
    public Track? CurrentTrack => _currentIndex >= 0 && _currentIndex < _items.Count
        ? _items[_currentIndex]
        : null;

    /// <summary>
    /// Total number of tracks in the playlist
    /// </summary>
    public int Count => _items.Count;

    /// <summary>
    /// Total duration of all tracks in the playlist
    /// </summary>
    public TimeSpan TotalDuration => TimeSpan.FromTicks(_items.Sum(t => t.Duration.Ticks));

    /// <summary>
    /// Whether shuffle mode is enabled
    /// </summary>
    public bool IsShuffleEnabled { get; set; }

    /// <summary>
    /// Repeat mode for the playlist
    /// </summary>
    public RepeatMode RepeatMode { get; set; } = RepeatMode.None;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a new empty playlist
    /// </summary>
    public Playlist()
    {
        // DEBUG: Log playlist creation
        System.Diagnostics.Debug.WriteLine($"[Playlist] New playlist created: {Name}");
    }

    /// <summary>
    /// Creates a playlist with a specific name
    /// </summary>
    /// <param name="name">Playlist name</param>
    public Playlist(string name) : this()
    {
        Name = name;
    }

    /// <summary>
    /// Creates a playlist with initial tracks
    /// </summary>
    /// <param name="name">Playlist name</param>
    /// <param name="tracks">Initial tracks to add</param>
    public Playlist(string name, IEnumerable<Track> tracks) : this(name)
    {
        _items.AddRange(tracks);
        LastModified = DateTime.UtcNow;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Adds a track to the end of the playlist
    /// </summary>
    /// <param name="track">Track to add</param>
    public void Add(Track track)
    {
        if (track == null)
        {
            System.Diagnostics.Debug.WriteLine("[Playlist] WARNING: Attempted to add null track");
            return;
        }

        _items.Add(track);
        LastModified = DateTime.UtcNow;

        // DEBUG: Log track addition
        System.Diagnostics.Debug.WriteLine($"[Playlist] Added track: {track.DisplayName} (Total: {Count})");
    }

    /// <summary>
    /// Adds multiple tracks to the playlist
    /// </summary>
    /// <param name="tracks">Tracks to add</param>
    public void AddRange(IEnumerable<Track> tracks)
    {
        var trackList = tracks?.ToList() ?? new List<Track>();
        _items.AddRange(trackList);
        LastModified = DateTime.UtcNow;

        // DEBUG: Log bulk addition
        System.Diagnostics.Debug.WriteLine($"[Playlist] Added {trackList.Count} tracks (Total: {Count})");
    }

    /// <summary>
    /// Inserts a track at a specific position
    /// </summary>
    /// <param name="index">Position to insert at</param>
    /// <param name="track">Track to insert</param>
    public void Insert(int index, Track track)
    {
        if (index < 0 || index > _items.Count)
        {
            System.Diagnostics.Debug.WriteLine($"[Playlist] ERROR: Invalid insert index {index}");
            return;
        }

        _items.Insert(index, track);
        LastModified = DateTime.UtcNow;

        // Adjust current index if needed
        if (_currentIndex >= index)
        {
            _currentIndex++;
        }

        // DEBUG: Log insertion
        System.Diagnostics.Debug.WriteLine($"[Playlist] Inserted track at index {index}: {track.DisplayName}");
    }

    /// <summary>
    /// Removes a track from the playlist
    /// </summary>
    /// <param name="track">Track to remove</param>
    /// <returns>True if track was found and removed</returns>
    public bool Remove(Track track)
    {
        int index = _items.IndexOf(track);
        if (index >= 0)
        {
            return RemoveAt(index);
        }
        return false;
    }

    /// <summary>
    /// Removes a track at a specific index
    /// </summary>
    /// <param name="index">Index to remove</param>
    /// <returns>True if removal was successful</returns>
    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            System.Diagnostics.Debug.WriteLine($"[Playlist] ERROR: Invalid remove index {index}");
            return false;
        }

        var track = _items[index];
        _items.RemoveAt(index);
        LastModified = DateTime.UtcNow;

        // Adjust current index
        if (_currentIndex >= index && _currentIndex > 0)
        {
            _currentIndex--;
        }
        else if (_currentIndex >= _items.Count)
        {
            _currentIndex = _items.Count - 1;
        }

        // DEBUG: Log removal
        System.Diagnostics.Debug.WriteLine($"[Playlist] Removed track at index {index}: {track.DisplayName}");
        return true;
    }

    /// <summary>
    /// Clears all tracks from the playlist
    /// </summary>
    public void Clear()
    {
        _items.Clear();
        _currentIndex = -1;
        LastModified = DateTime.UtcNow;

        // DEBUG: Log clear
        System.Diagnostics.Debug.WriteLine("[Playlist] Playlist cleared");
    }

    /// <summary>
    /// Moves to the next track in the playlist
    /// </summary>
    /// <returns>The next track, or null if at end (and not repeating)</returns>
    public Track? MoveNext()
    {
        if (_items.Count == 0)
        {
            return null;
        }

        if (IsShuffleEnabled)
        {
            // Pick a random track (excluding current if possible)
            var random = new Random();
            int newIndex;
            if (_items.Count > 1)
            {
                do
                {
                    newIndex = random.Next(_items.Count);
                } while (newIndex == _currentIndex);
            }
            else
            {
                newIndex = 0;
            }
            _currentIndex = newIndex;
        }
        else
        {
            _currentIndex++;
            if (_currentIndex >= _items.Count)
            {
                switch (RepeatMode)
                {
                    case RepeatMode.All:
                        _currentIndex = 0;
                        break;
                    case RepeatMode.One:
                        _currentIndex = Math.Max(0, _currentIndex - 1);
                        break;
                    default:
                        _currentIndex = -1;
                        break;
                }
            }
        }

        // DEBUG: Log navigation
        System.Diagnostics.Debug.WriteLine($"[Playlist] MoveNext -> Index: {_currentIndex}, Track: {CurrentTrack?.DisplayName ?? "None"}");
        return CurrentTrack;
    }

    /// <summary>
    /// Moves to the previous track in the playlist
    /// </summary>
    /// <returns>The previous track, or null if at start</returns>
    public Track? MovePrevious()
    {
        if (_items.Count == 0)
        {
            return null;
        }

        _currentIndex--;
        if (_currentIndex < 0)
        {
            switch (RepeatMode)
            {
                case RepeatMode.All:
                    _currentIndex = _items.Count - 1;
                    break;
                default:
                    _currentIndex = 0;
                    break;
            }
        }

        // DEBUG: Log navigation
        System.Diagnostics.Debug.WriteLine($"[Playlist] MovePrevious -> Index: {_currentIndex}, Track: {CurrentTrack?.DisplayName ?? "None"}");
        return CurrentTrack;
    }

    /// <summary>
    /// Gets a track at a specific index
    /// </summary>
    /// <param name="index">Index of the track</param>
    /// <returns>Track at the index, or null if out of bounds</returns>
    public Track? GetTrackAt(int index)
    {
        if (index >= 0 && index < _items.Count)
        {
            return _items[index];
        }
        return null;
    }

    /// <summary>
    /// Shuffles the playlist order
    /// </summary>
    public void Shuffle()
    {
        var currentTrack = CurrentTrack;
        var random = new Random();
        var shuffled = _items.OrderBy(_ => random.Next()).ToList();
        _items.Clear();
        _items.AddRange(shuffled);
        LastModified = DateTime.UtcNow;

        // Restore current track position
        if (currentTrack != null)
        {
            _currentIndex = _items.IndexOf(currentTrack);
        }

        // DEBUG: Log shuffle
        System.Diagnostics.Debug.WriteLine("[Playlist] Playlist shuffled");
    }

    /// <summary>
    /// Sorts the playlist by a specific property
    /// </summary>
    /// <param name="property">Property to sort by</param>
    /// <param name="ascending">Sort direction</param>
    public void SortBy(PlaylistSortProperty property, bool ascending = true)
    {
        var currentTrack = CurrentTrack;

        IOrderedEnumerable<Track> sorted = property switch
        {
            PlaylistSortProperty.Title => ascending
                ? _items.OrderBy(t => t.Title)
                : _items.OrderByDescending(t => t.Title),
            PlaylistSortProperty.Artist => ascending
                ? _items.OrderBy(t => t.Artist).ThenBy(t => t.Album).ThenBy(t => t.TrackNumber)
                : _items.OrderByDescending(t => t.Artist).ThenByDescending(t => t.Album).ThenByDescending(t => t.TrackNumber),
            PlaylistSortProperty.Album => ascending
                ? _items.OrderBy(t => t.Album).ThenBy(t => t.TrackNumber)
                : _items.OrderByDescending(t => t.Album).ThenByDescending(t => t.TrackNumber),
            PlaylistSortProperty.Duration => ascending
                ? _items.OrderBy(t => t.Duration)
                : _items.OrderByDescending(t => t.Duration),
            PlaylistSortProperty.DateAdded => ascending
                ? _items.OrderBy(t => t.DateAdded)
                : _items.OrderByDescending(t => t.DateAdded),
            _ => _items.OrderBy(t => t.Title)
        };

        var sortedList = sorted.ToList();
        _items.Clear();
        _items.AddRange(sortedList);
        LastModified = DateTime.UtcNow;

        // Restore current track position
        if (currentTrack != null)
        {
            _currentIndex = _items.IndexOf(currentTrack);
        }

        // DEBUG: Log sort
        System.Diagnostics.Debug.WriteLine($"[Playlist] Sorted by {property} ({(ascending ? "ASC" : "DESC")})");
    }

    /// <summary>
    /// Returns string representation of the playlist
    /// </summary>
    public override string ToString()
    {
        return $"[Playlist] {Name} ({Count} tracks, {TotalDuration:hh\\:mm\\:ss})";
    }

    #endregion
}

/// <summary>
/// Repeat mode options for playlist playback
/// </summary>
public enum RepeatMode
{
    /// <summary>No repeat - stop at end</summary>
    None,
    /// <summary>Repeat entire playlist</summary>
    All,
    /// <summary>Repeat current track</summary>
    One
}

/// <summary>
/// Properties available for playlist sorting
/// </summary>
public enum PlaylistSortProperty
{
    Title,
    Artist,
    Album,
    Duration,
    DateAdded
}
