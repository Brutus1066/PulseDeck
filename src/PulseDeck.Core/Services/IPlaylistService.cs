// ============================================================================
// PulseDeck - Playlist Service Interface
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Contract for playlist management operations
// ============================================================================

using PulseDeck.Core.Models;

namespace PulseDeck.Core.Services;

/// <summary>
/// Contract for playlist management service.
/// Handles playlist creation, modification, and persistence.
/// </summary>
public interface IPlaylistService
{
    #region Events

    /// <summary>
    /// Raised when the active playlist changes
    /// </summary>
    event EventHandler<PlaylistChangedEventArgs>? PlaylistChanged;

    /// <summary>
    /// Raised when the current track changes
    /// </summary>
    event EventHandler<CurrentTrackChangedEventArgs>? CurrentTrackChanged;

    #endregion

    #region Properties

    /// <summary>
    /// The currently active playlist
    /// </summary>
    Playlist ActivePlaylist { get; }

    /// <summary>
    /// List of all saved playlists
    /// </summary>
    IReadOnlyList<Playlist> SavedPlaylists { get; }

    /// <summary>
    /// Currently playing track
    /// </summary>
    Track? CurrentTrack { get; }

    /// <summary>
    /// Index of currently playing track
    /// </summary>
    int CurrentIndex { get; }

    /// <summary>
    /// Whether shuffle mode is enabled
    /// </summary>
    bool IsShuffleEnabled { get; set; }

    /// <summary>
    /// Current repeat mode
    /// </summary>
    RepeatMode RepeatMode { get; set; }

    #endregion

    #region Playlist Management Methods

    /// <summary>
    /// Creates a new empty playlist
    /// </summary>
    /// <param name="name">Playlist name</param>
    /// <returns>The new playlist</returns>
    Playlist CreatePlaylist(string name);

    /// <summary>
    /// Deletes a saved playlist
    /// </summary>
    /// <param name="playlistId">ID of playlist to delete</param>
    void DeletePlaylist(Guid playlistId);

    /// <summary>
    /// Renames a playlist
    /// </summary>
    /// <param name="playlistId">ID of playlist to rename</param>
    /// <param name="newName">New name</param>
    void RenamePlaylist(Guid playlistId, string newName);

    /// <summary>
    /// Sets the active playlist
    /// </summary>
    /// <param name="playlist">Playlist to make active</param>
    void SetActivePlaylist(Playlist playlist);

    #endregion

    #region Track Management Methods

    /// <summary>
    /// Adds files to the active playlist
    /// </summary>
    /// <param name="filePaths">Paths to audio files</param>
    /// <param name="progress">Progress callback</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddFilesAsync(IEnumerable<string> filePaths, IProgress<int>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a folder (recursively) to the active playlist
    /// </summary>
    /// <param name="folderPath">Path to folder</param>
    /// <param name="progress">Progress callback</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddFolderAsync(string folderPath, IProgress<int>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a track from the active playlist
    /// </summary>
    /// <param name="index">Index of track to remove</param>
    void RemoveTrack(int index);

    /// <summary>
    /// Clears all tracks from the active playlist
    /// </summary>
    void ClearPlaylist();

    /// <summary>
    /// Moves a track within the playlist
    /// </summary>
    /// <param name="fromIndex">Current index</param>
    /// <param name="toIndex">Target index</param>
    void MoveTrack(int fromIndex, int toIndex);

    #endregion

    #region Playback Navigation Methods

    /// <summary>
    /// Selects a track by index
    /// </summary>
    /// <param name="index">Index to select</param>
    /// <returns>Selected track</returns>
    Track? SelectTrack(int index);

    /// <summary>
    /// Moves to the next track
    /// </summary>
    /// <returns>Next track, or null if at end</returns>
    Track? NextTrack();

    /// <summary>
    /// Moves to the previous track
    /// </summary>
    /// <returns>Previous track, or first if at start</returns>
    Track? PreviousTrack();

    #endregion

    #region Sorting Methods

    /// <summary>
    /// Shuffles the playlist
    /// </summary>
    void ShufflePlaylist();

    /// <summary>
    /// Sorts the playlist by a property
    /// </summary>
    /// <param name="property">Property to sort by</param>
    /// <param name="ascending">Sort direction</param>
    void SortPlaylist(PlaylistSortProperty property, bool ascending = true);

    #endregion

    #region Import/Export Methods

    /// <summary>
    /// Loads a playlist from an M3U file
    /// </summary>
    /// <param name="filePath">Path to M3U file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<Playlist> LoadM3UAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the active playlist to an M3U file
    /// </summary>
    /// <param name="filePath">Path to save to</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SaveM3UAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a playlist from a PLS file
    /// </summary>
    /// <param name="filePath">Path to PLS file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<Playlist> LoadPLSAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the active playlist to a PLS file
    /// </summary>
    /// <param name="filePath">Path to save to</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SavePLSAsync(string filePath, CancellationToken cancellationToken = default);

    #endregion
}

#region Event Args

/// <summary>
/// Event args for playlist changes
/// </summary>
public class PlaylistChangedEventArgs : EventArgs
{
    public Playlist? OldPlaylist { get; init; }
    public Playlist NewPlaylist { get; init; } = null!;
    public PlaylistChangeType ChangeType { get; init; }
}

/// <summary>
/// Event args for current track changes
/// </summary>
public class CurrentTrackChangedEventArgs : EventArgs
{
    public Track? PreviousTrack { get; init; }
    public Track? NewTrack { get; init; }
    public int OldIndex { get; init; }
    public int NewIndex { get; init; }
}

/// <summary>
/// Types of playlist changes
/// </summary>
public enum PlaylistChangeType
{
    Created,
    Loaded,
    Modified,
    Cleared,
    Deleted
}

#endregion
