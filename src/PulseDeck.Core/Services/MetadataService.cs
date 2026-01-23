// ============================================================================
// PulseDeck - TagLib# Metadata Service Implementation
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Extracts audio metadata using TagLib#
// ============================================================================

using System.Diagnostics;
using Microsoft.Extensions.Logging;
using PulseDeck.Core.Models;
using TagLib;

namespace PulseDeck.Core.Services;

/// <summary>
/// TagLib#-based implementation of the metadata service.
/// Extracts ID3, FLAC, Vorbis, and other audio tags.
/// </summary>
public class MetadataService : IMetadataService
{
    #region Fields

    private readonly ILogger<MetadataService> _logger;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new MetadataService instance
    /// </summary>
    /// <param name="logger">Logger for diagnostics</param>
    public MetadataService(ILogger<MetadataService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // DEBUG: Log initialization
        Debug.WriteLine("[MetadataService] MetadataService initialized");
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Extracts metadata from an audio file
    /// </summary>
    public async Task<Track> ExtractMetadataAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty", nameof(filePath));

        if (!System.IO.File.Exists(filePath))
            throw new FileNotFoundException("Audio file not found", filePath);

        // DEBUG: Log extraction start
        Debug.WriteLine($"[MetadataService] Extracting metadata from: {filePath}");

        // Run on thread pool to avoid blocking
        return await Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                using var tagFile = TagLib.File.Create(filePath);

                var track = new Track
                {
                    Id = Guid.NewGuid(),
                    FilePath = filePath,
                    Title = !string.IsNullOrWhiteSpace(tagFile.Tag.Title)
                        ? tagFile.Tag.Title
                        : Path.GetFileNameWithoutExtension(filePath),
                    Artist = string.Join(", ", tagFile.Tag.Performers ?? Array.Empty<string>()),
                    Album = tagFile.Tag.Album ?? string.Empty,
                    AlbumArtist = string.Join(", ", tagFile.Tag.AlbumArtists ?? Array.Empty<string>()),
                    TrackNumber = (int)tagFile.Tag.Track,
                    DiscNumber = (int)tagFile.Tag.Disc,
                    Year = (int)tagFile.Tag.Year,
                    Genre = string.Join(", ", tagFile.Tag.Genres ?? Array.Empty<string>()),
                    Duration = tagFile.Properties.Duration,
                    FileSize = new FileInfo(filePath).Length,
                    Codec = GetCodecName(tagFile),
                    Bitrate = tagFile.Properties.AudioBitrate,
                    SampleRate = tagFile.Properties.AudioSampleRate,
                    Channels = tagFile.Properties.AudioChannels,
                    FileModifiedDate = System.IO.File.GetLastWriteTime(filePath),
                    DateAdded = DateTime.UtcNow
                };

                // DEBUG: Log successful extraction
                Debug.WriteLine($"[MetadataService] Extracted: {track.DisplayName} ({track.DurationString})");
                _logger.LogDebug("Extracted metadata for: {Title} by {Artist}", track.Title, track.Artist);

                return track;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to extract metadata from: {Path}", filePath);

                // Return basic track with filename as title
                return new Track
                {
                    Id = Guid.NewGuid(),
                    FilePath = filePath,
                    Title = Path.GetFileNameWithoutExtension(filePath),
                    FileSize = new FileInfo(filePath).Length,
                    FileModifiedDate = System.IO.File.GetLastWriteTime(filePath),
                    DateAdded = DateTime.UtcNow
                };
            }
        }, cancellationToken);
    }

    /// <summary>
    /// Extracts metadata from multiple files in parallel
    /// </summary>
    public async Task<IReadOnlyList<Track>> ExtractMetadataBatchAsync(
        IEnumerable<string> filePaths,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var fileList = filePaths.ToList();
        var results = new List<Track>(fileList.Count);
        int processed = 0;

        // DEBUG: Log batch start
        Debug.WriteLine($"[MetadataService] Starting batch extraction of {fileList.Count} files");
        _logger.LogInformation("Starting metadata extraction for {Count} files", fileList.Count);

        // Process in parallel with limited concurrency
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Environment.ProcessorCount,
            CancellationToken = cancellationToken
        };

        var lockObj = new object();

        await Parallel.ForEachAsync(fileList, parallelOptions, async (filePath, ct) =>
        {
            try
            {
                var track = await ExtractMetadataAsync(filePath, ct);

                lock (lockObj)
                {
                    results.Add(track);
                    processed++;
                    progress?.Report(processed);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MetadataService] ERROR: Failed to process {filePath}: {ex.Message}");
            }
        });

        // DEBUG: Log batch complete
        Debug.WriteLine($"[MetadataService] Batch extraction complete: {results.Count}/{fileList.Count} files");
        _logger.LogInformation("Metadata extraction complete: {Success}/{Total} files", results.Count, fileList.Count);

        return results.AsReadOnly();
    }

    /// <summary>
    /// Extracts album art from an audio file
    /// </summary>
    public async Task<byte[]?> ExtractAlbumArtAsync(string filePath)
    {
        if (!System.IO.File.Exists(filePath)) return null;

        return await Task.Run(() =>
        {
            try
            {
                using var tagFile = TagLib.File.Create(filePath);

                if (tagFile.Tag.Pictures != null && tagFile.Tag.Pictures.Length > 0)
                {
                    // Get the first picture (usually front cover)
                    var picture = tagFile.Tag.Pictures[0];

                    // DEBUG: Log album art found
                    Debug.WriteLine($"[MetadataService] Found album art: {picture.Type}, {picture.Data.Count} bytes");

                    return picture.Data.Data;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MetadataService] WARNING: Failed to extract album art: {ex.Message}");
            }

            return null;
        });
    }

    /// <summary>
    /// Writes metadata to an audio file
    /// </summary>
    public async Task WriteMetadataAsync(Track track, CancellationToken cancellationToken = default)
    {
        if (track == null)
            throw new ArgumentNullException(nameof(track));

        if (!System.IO.File.Exists(track.FilePath))
            throw new FileNotFoundException("Audio file not found", track.FilePath);

        // DEBUG: Log write start
        Debug.WriteLine($"[MetadataService] Writing metadata to: {track.FilePath}");

        await Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                using var tagFile = TagLib.File.Create(track.FilePath);

                tagFile.Tag.Title = track.Title;
                tagFile.Tag.Performers = track.Artist.Split(',').Select(a => a.Trim()).ToArray();
                tagFile.Tag.Album = track.Album;
                tagFile.Tag.AlbumArtists = track.AlbumArtist.Split(',').Select(a => a.Trim()).ToArray();
                tagFile.Tag.Track = (uint)track.TrackNumber;
                tagFile.Tag.Disc = (uint)track.DiscNumber;
                tagFile.Tag.Year = (uint)track.Year;
                tagFile.Tag.Genres = track.Genre.Split(',').Select(g => g.Trim()).ToArray();

                tagFile.Save();

                // DEBUG: Log successful write
                Debug.WriteLine($"[MetadataService] Metadata written successfully to: {track.FilePath}");
                _logger.LogInformation("Wrote metadata to: {Path}", track.FilePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write metadata to: {Path}", track.FilePath);
                throw;
            }
        }, cancellationToken);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Gets a friendly codec name from the file
    /// </summary>
    private static string GetCodecName(TagLib.File tagFile)
    {
        var extension = Path.GetExtension(tagFile.Name)?.ToUpperInvariant().TrimStart('.') ?? "Unknown";

        // Map common formats
        return extension switch
        {
            "MP3" => "MP3",
            "FLAC" => "FLAC",
            "OGG" => "Vorbis",
            "WAV" => "WAV/PCM",
            "WMA" => "WMA",
            "AAC" => "AAC",
            "M4A" => "AAC",
            "AIFF" => "AIFF",
            _ => extension
        };
    }

    #endregion
}
