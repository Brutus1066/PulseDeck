// ============================================================================
// PulseDeck - Metadata Service Interface
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Contract for audio metadata extraction
// ============================================================================

using PulseDeck.Core.Models;

namespace PulseDeck.Core.Services;

/// <summary>
/// Contract for audio metadata extraction service.
/// Reads ID3/FLAC/Vorbis tags from audio files.
/// </summary>
public interface IMetadataService
{
    /// <summary>
    /// Extracts metadata from an audio file and creates a Track object
    /// </summary>
    /// <param name="filePath">Path to the audio file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Track with populated metadata</returns>
    Task<Track> ExtractMetadataAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Extracts metadata from multiple files in parallel
    /// </summary>
    /// <param name="filePaths">Paths to audio files</param>
    /// <param name="progress">Progress callback</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tracks with metadata</returns>
    Task<IReadOnlyList<Track>> ExtractMetadataBatchAsync(
        IEnumerable<string> filePaths,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Extracts album art from an audio file
    /// </summary>
    /// <param name="filePath">Path to the audio file</param>
    /// <returns>Album art as byte array, or null if none found</returns>
    Task<byte[]?> ExtractAlbumArtAsync(string filePath);

    /// <summary>
    /// Writes metadata to an audio file
    /// </summary>
    /// <param name="track">Track with metadata to write</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task WriteMetadataAsync(Track track, CancellationToken cancellationToken = default);
}
