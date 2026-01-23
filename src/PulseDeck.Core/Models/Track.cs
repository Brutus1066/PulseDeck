// ============================================================================
// PulseDeck - Track Model
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Represents a single audio track with metadata
// ============================================================================

namespace PulseDeck.Core.Models;

/// <summary>
/// Represents a single audio track in the PulseDeck library.
/// Contains all metadata extracted from the audio file's tags.
/// </summary>
public class Track
{
    #region Properties

    /// <summary>
    /// Unique identifier for this track in the database
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Track title extracted from metadata or filename
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Artist name(s) - may contain multiple artists separated by commas
    /// </summary>
    public string Artist { get; set; } = string.Empty;

    /// <summary>
    /// Album name this track belongs to
    /// </summary>
    public string Album { get; set; } = string.Empty;

    /// <summary>
    /// Album artist (may differ from track artist on compilations)
    /// </summary>
    public string AlbumArtist { get; set; } = string.Empty;

    /// <summary>
    /// Track number within the album
    /// </summary>
    public int TrackNumber { get; set; }

    /// <summary>
    /// Disc number for multi-disc albums
    /// </summary>
    public int DiscNumber { get; set; } = 1;

    /// <summary>
    /// Year the track was released
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Genre classification
    /// </summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>
    /// Duration of the track
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Full file path to the audio file
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// File size in bytes
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Audio codec (e.g., "MP3", "FLAC", "OGG")
    /// </summary>
    public string Codec { get; set; } = string.Empty;

    /// <summary>
    /// Bitrate in kbps
    /// </summary>
    public int Bitrate { get; set; }

    /// <summary>
    /// Sample rate in Hz (e.g., 44100, 96000)
    /// </summary>
    public int SampleRate { get; set; }

    /// <summary>
    /// Number of audio channels (1=mono, 2=stereo)
    /// </summary>
    public int Channels { get; set; }

    /// <summary>
    /// Last modified timestamp of the file
    /// </summary>
    public DateTime FileModifiedDate { get; set; }

    /// <summary>
    /// When this track was added to the library
    /// </summary>
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Number of times this track has been played
    /// </summary>
    public int PlayCount { get; set; }

    /// <summary>
    /// Last time this track was played
    /// </summary>
    public DateTime? LastPlayedDate { get; set; }

    /// <summary>
    /// User rating (0-5 stars, 0 means unrated)
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Whether this track is marked as favorite
    /// </summary>
    public bool IsFavorite { get; set; }

    /// <summary>
    /// Track index in the current playlist (1-based for display)
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// Optional embedded album art as byte array
    /// </summary>
    public byte[]? AlbumArt { get; set; }

    #endregion

    #region Computed Properties

    /// <summary>
    /// Display-friendly duration string (MM:SS or HH:MM:SS for long tracks)
    /// </summary>
    public string DurationString => Duration.TotalHours >= 1
        ? Duration.ToString(@"h\:mm\:ss")
        : Duration.ToString(@"m\:ss");

    /// <summary>
    /// Display string combining artist and title
    /// </summary>
    public string DisplayName => string.IsNullOrWhiteSpace(Artist)
        ? Title
        : $"{Artist} - {Title}";

    /// <summary>
    /// File extension without the dot
    /// </summary>
    public string FileExtension => Path.GetExtension(FilePath)?.TrimStart('.').ToUpperInvariant() ?? string.Empty;

    #endregion

    #region Methods

    /// <summary>
    /// Creates a Track from a file path with default metadata
    /// </summary>
    /// <param name="filePath">Full path to the audio file</param>
    /// <returns>A new Track instance with basic info</returns>
    public static Track FromFilePath(string filePath)
    {
        // DEBUG: Log track creation from file path
        System.Diagnostics.Debug.WriteLine($"[Track] Creating track from file: {filePath}");

        return new Track
        {
            Id = Guid.NewGuid(),
            FilePath = filePath,
            Title = Path.GetFileNameWithoutExtension(filePath),
            DateAdded = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Returns a string representation of this track
    /// </summary>
    public override string ToString()
    {
        return $"[Track] {DisplayName} ({DurationString})";
    }

    /// <summary>
    /// Equality comparison based on file path
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is Track other)
        {
            return string.Equals(FilePath, other.FilePath, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    /// <summary>
    /// Hash code based on file path for dictionary usage
    /// </summary>
    public override int GetHashCode()
    {
        return FilePath?.ToLowerInvariant().GetHashCode() ?? 0;
    }

    #endregion
}
