// ============================================================================
// PulseDeck - Playlist Service Implementation
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Manages playlists, track ordering, and M3U/PLS file support
// ============================================================================

using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;
using PulseDeck.Core.Models;

namespace PulseDeck.Core.Services;

/// <summary>
/// Manages playlists, navigation, and import/export functionality.
/// </summary>
public class PlaylistService : IPlaylistService
{
    #region Constants

    // Supported audio extensions for scanning
    private static readonly string[] AudioExtensions =
    {
        ".mp3", ".wav", ".flac", ".ogg", ".wma", ".aac", ".m4a", ".aiff"
    };

    #endregion

    #region Fields

    private readonly ILogger<PlaylistService> _logger;
    private readonly IMetadataService _metadataService;
    private readonly List<Playlist> _savedPlaylists = new();
    private Playlist _activePlaylist;

    #endregion

    #region Events

    public event EventHandler<PlaylistChangedEventArgs>? PlaylistChanged;
    public event EventHandler<CurrentTrackChangedEventArgs>? CurrentTrackChanged;

    #endregion

    #region Properties

    public Playlist ActivePlaylist => _activePlaylist;
    public IReadOnlyList<Playlist> SavedPlaylists => _savedPlaylists.AsReadOnly();
    public Track? CurrentTrack => _activePlaylist.CurrentTrack;
    public int CurrentIndex => _activePlaylist.CurrentIndex;

    public bool IsShuffleEnabled
    {
        get => _activePlaylist.IsShuffleEnabled;
        set => _activePlaylist.IsShuffleEnabled = value;
    }

    public RepeatMode RepeatMode
    {
        get => _activePlaylist.RepeatMode;
        set => _activePlaylist.RepeatMode = value;
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new PlaylistService instance
    /// </summary>
    /// <param name="logger">Logger for diagnostics</param>
    /// <param name="metadataService">Metadata extraction service</param>
    public PlaylistService(ILogger<PlaylistService> logger, IMetadataService metadataService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _metadataService = metadataService ?? throw new ArgumentNullException(nameof(metadataService));

        // Create default playlist
        _activePlaylist = new Playlist("Now Playing");

        // DEBUG: Log initialization
        Debug.WriteLine("[PlaylistService] PlaylistService initialized");
        _logger.LogInformation("PlaylistService initialized");
    }

    #endregion

    #region Playlist Management Methods

    /// <summary>
    /// Creates a new empty playlist
    /// </summary>
    public Playlist CreatePlaylist(string name)
    {
        var playlist = new Playlist(name);
        _savedPlaylists.Add(playlist);

        // DEBUG: Log playlist creation
        Debug.WriteLine($"[PlaylistService] Created playlist: {name}");
        _logger.LogInformation("Created playlist: {Name}", name);

        return playlist;
    }

    /// <summary>
    /// Deletes a saved playlist
    /// </summary>
    public void DeletePlaylist(Guid playlistId)
    {
        var playlist = _savedPlaylists.FirstOrDefault(p => p.Id == playlistId);
        if (playlist != null)
        {
            _savedPlaylists.Remove(playlist);

            // DEBUG: Log deletion
            Debug.WriteLine($"[PlaylistService] Deleted playlist: {playlist.Name}");
            _logger.LogInformation("Deleted playlist: {Name}", playlist.Name);

            PlaylistChanged?.Invoke(this, new PlaylistChangedEventArgs
            {
                OldPlaylist = playlist,
                NewPlaylist = _activePlaylist,
                ChangeType = PlaylistChangeType.Deleted
            });
        }
    }

    /// <summary>
    /// Renames a playlist
    /// </summary>
    public void RenamePlaylist(Guid playlistId, string newName)
    {
        var playlist = _savedPlaylists.FirstOrDefault(p => p.Id == playlistId);
        if (playlist != null)
        {
            var oldName = playlist.Name;
            playlist.Name = newName;

            // DEBUG: Log rename
            Debug.WriteLine($"[PlaylistService] Renamed playlist: {oldName} -> {newName}");
            _logger.LogInformation("Renamed playlist from {OldName} to {NewName}", oldName, newName);
        }
    }

    /// <summary>
    /// Sets the active playlist
    /// </summary>
    public void SetActivePlaylist(Playlist playlist)
    {
        var oldPlaylist = _activePlaylist;
        _activePlaylist = playlist ?? throw new ArgumentNullException(nameof(playlist));

        // DEBUG: Log active playlist change
        Debug.WriteLine($"[PlaylistService] Active playlist set to: {playlist.Name}");
        _logger.LogInformation("Active playlist changed to: {Name}", playlist.Name);

        PlaylistChanged?.Invoke(this, new PlaylistChangedEventArgs
        {
            OldPlaylist = oldPlaylist,
            NewPlaylist = _activePlaylist,
            ChangeType = PlaylistChangeType.Loaded
        });
    }

    #endregion

    #region Track Management Methods

    /// <summary>
    /// Adds files to the active playlist
    /// </summary>
    public async Task AddFilesAsync(IEnumerable<string> filePaths, IProgress<int>? progress = null, CancellationToken cancellationToken = default)
    {
        var files = filePaths
            .Where(f => File.Exists(f) && IsAudioFile(f))
            .ToList();

        // DEBUG: Log add start
        Debug.WriteLine($"[PlaylistService] Adding {files.Count} files to playlist");
        _logger.LogInformation("Adding {Count} files to playlist", files.Count);

        // Extract metadata for all files
        var tracks = await _metadataService.ExtractMetadataBatchAsync(files, progress, cancellationToken);

        // Add to playlist
        _activePlaylist.AddRange(tracks);

        // DEBUG: Log add complete
        Debug.WriteLine($"[PlaylistService] Added {tracks.Count} tracks. Total: {_activePlaylist.Count}");
        _logger.LogInformation("Added {Count} tracks to playlist. Total: {Total}", tracks.Count, _activePlaylist.Count);

        RaisePlaylistModified();
    }

    /// <summary>
    /// Adds a folder recursively to the active playlist
    /// </summary>
    public async Task AddFolderAsync(string folderPath, IProgress<int>? progress = null, CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(folderPath))
        {
            Debug.WriteLine($"[PlaylistService] ERROR: Folder not found: {folderPath}");
            throw new DirectoryNotFoundException($"Folder not found: {folderPath}");
        }

        // DEBUG: Log folder scan start
        Debug.WriteLine($"[PlaylistService] Scanning folder: {folderPath}");
        _logger.LogInformation("Scanning folder for audio files: {Path}", folderPath);

        // Find all audio files recursively
        var files = Directory.EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories)
            .Where(IsAudioFile)
            .ToList();

        // DEBUG: Log files found
        Debug.WriteLine($"[PlaylistService] Found {files.Count} audio files");

        // Add files
        await AddFilesAsync(files, progress, cancellationToken);
    }

    /// <summary>
    /// Removes a track at a specific index
    /// </summary>
    public void RemoveTrack(int index)
    {
        if (index >= 0 && index < _activePlaylist.Count)
        {
            _activePlaylist.RemoveAt(index);
            RaisePlaylistModified();
        }
    }

    /// <summary>
    /// Clears all tracks from the active playlist
    /// </summary>
    public void ClearPlaylist()
    {
        _activePlaylist.Clear();

        // DEBUG: Log clear
        Debug.WriteLine("[PlaylistService] Playlist cleared");
        _logger.LogInformation("Playlist cleared");

        PlaylistChanged?.Invoke(this, new PlaylistChangedEventArgs
        {
            NewPlaylist = _activePlaylist,
            ChangeType = PlaylistChangeType.Cleared
        });
    }

    /// <summary>
    /// Moves a track within the playlist
    /// </summary>
    public void MoveTrack(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= _activePlaylist.Count) return;
        if (toIndex < 0 || toIndex >= _activePlaylist.Count) return;
        if (fromIndex == toIndex) return;

        var track = _activePlaylist.GetTrackAt(fromIndex);
        if (track == null) return;

        _activePlaylist.RemoveAt(fromIndex);
        _activePlaylist.Insert(toIndex, track);

        // DEBUG: Log move
        Debug.WriteLine($"[PlaylistService] Moved track from {fromIndex} to {toIndex}");

        RaisePlaylistModified();
    }

    #endregion

    #region Playback Navigation Methods

    /// <summary>
    /// Selects a track by index
    /// </summary>
    public Track? SelectTrack(int index)
    {
        var previousIndex = _activePlaylist.CurrentIndex;
        var previousTrack = _activePlaylist.CurrentTrack;

        _activePlaylist.CurrentIndex = index;
        var newTrack = _activePlaylist.CurrentTrack;

        // DEBUG: Log track selection
        Debug.WriteLine($"[PlaylistService] Selected track at index {index}: {newTrack?.DisplayName ?? "None"}");

        CurrentTrackChanged?.Invoke(this, new CurrentTrackChangedEventArgs
        {
            PreviousTrack = previousTrack,
            NewTrack = newTrack,
            OldIndex = previousIndex,
            NewIndex = index
        });

        return newTrack;
    }

    /// <summary>
    /// Moves to the next track
    /// </summary>
    public Track? NextTrack()
    {
        var previousIndex = _activePlaylist.CurrentIndex;
        var previousTrack = _activePlaylist.CurrentTrack;

        var newTrack = _activePlaylist.MoveNext();

        // DEBUG: Log next track
        Debug.WriteLine($"[PlaylistService] Next track: {newTrack?.DisplayName ?? "None"}");

        CurrentTrackChanged?.Invoke(this, new CurrentTrackChangedEventArgs
        {
            PreviousTrack = previousTrack,
            NewTrack = newTrack,
            OldIndex = previousIndex,
            NewIndex = _activePlaylist.CurrentIndex
        });

        return newTrack;
    }

    /// <summary>
    /// Moves to the previous track
    /// </summary>
    public Track? PreviousTrack()
    {
        var previousIndex = _activePlaylist.CurrentIndex;
        var previousTrack = _activePlaylist.CurrentTrack;

        var newTrack = _activePlaylist.MovePrevious();

        // DEBUG: Log previous track
        Debug.WriteLine($"[PlaylistService] Previous track: {newTrack?.DisplayName ?? "None"}");

        CurrentTrackChanged?.Invoke(this, new CurrentTrackChangedEventArgs
        {
            PreviousTrack = previousTrack,
            NewTrack = newTrack,
            OldIndex = previousIndex,
            NewIndex = _activePlaylist.CurrentIndex
        });

        return newTrack;
    }

    #endregion

    #region Sorting Methods

    /// <summary>
    /// Shuffles the playlist
    /// </summary>
    public void ShufflePlaylist()
    {
        _activePlaylist.Shuffle();
        RaisePlaylistModified();
    }

    /// <summary>
    /// Sorts the playlist by a property
    /// </summary>
    public void SortPlaylist(PlaylistSortProperty property, bool ascending = true)
    {
        _activePlaylist.SortBy(property, ascending);
        RaisePlaylistModified();
    }

    #endregion

    #region Import/Export Methods

    /// <summary>
    /// Loads a playlist from an M3U file
    /// </summary>
    public async Task<Playlist> LoadM3UAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("M3U file not found", filePath);

        // DEBUG: Log M3U loading
        Debug.WriteLine($"[PlaylistService] Loading M3U: {filePath}");
        _logger.LogInformation("Loading M3U playlist: {Path}", filePath);

        var playlist = new Playlist(Path.GetFileNameWithoutExtension(filePath));
        var basePath = Path.GetDirectoryName(filePath) ?? "";
        var filePaths = new List<string>();

        var lines = await File.ReadAllLinesAsync(filePath, cancellationToken);

        foreach (var line in lines)
        {
            // Skip empty lines and comments
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            // Resolve relative paths
            var trackPath = line.Trim();
            if (!Path.IsPathRooted(trackPath))
            {
                trackPath = Path.Combine(basePath, trackPath);
            }

            if (File.Exists(trackPath))
            {
                filePaths.Add(trackPath);
            }
        }

        // Extract metadata
        var tracks = await _metadataService.ExtractMetadataBatchAsync(filePaths, null, cancellationToken);
        playlist.AddRange(tracks);

        // DEBUG: Log M3U loaded
        Debug.WriteLine($"[PlaylistService] Loaded M3U with {playlist.Count} tracks");
        _logger.LogInformation("Loaded M3U playlist with {Count} tracks", playlist.Count);

        return playlist;
    }

    /// <summary>
    /// Saves the active playlist to an M3U file
    /// </summary>
    public async Task SaveM3UAsync(string filePath, CancellationToken cancellationToken = default)
    {
        // DEBUG: Log M3U saving
        Debug.WriteLine($"[PlaylistService] Saving M3U: {filePath}");
        _logger.LogInformation("Saving M3U playlist: {Path}", filePath);

        var sb = new StringBuilder();
        sb.AppendLine("#EXTM3U");
        sb.AppendLine($"#PLAYLIST:{_activePlaylist.Name}");

        foreach (var track in _activePlaylist.Items)
        {
            // Extended info line
            sb.AppendLine($"#EXTINF:{(int)track.Duration.TotalSeconds},{track.Artist} - {track.Title}");
            // File path
            sb.AppendLine(track.FilePath);
        }

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8, cancellationToken);

        // DEBUG: Log M3U saved
        Debug.WriteLine($"[PlaylistService] Saved M3U with {_activePlaylist.Count} tracks");
        _logger.LogInformation("Saved M3U playlist with {Count} tracks", _activePlaylist.Count);
    }

    /// <summary>
    /// Loads a playlist from a PLS file
    /// </summary>
    public async Task<Playlist> LoadPLSAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("PLS file not found", filePath);

        // DEBUG: Log PLS loading
        Debug.WriteLine($"[PlaylistService] Loading PLS: {filePath}");
        _logger.LogInformation("Loading PLS playlist: {Path}", filePath);

        var playlist = new Playlist(Path.GetFileNameWithoutExtension(filePath));
        var basePath = Path.GetDirectoryName(filePath) ?? "";
        var filePaths = new List<string>();

        var lines = await File.ReadAllLinesAsync(filePath, cancellationToken);

        foreach (var line in lines)
        {
            // Look for File1=, File2=, etc.
            if (line.StartsWith("File", StringComparison.OrdinalIgnoreCase) && line.Contains('='))
            {
                var trackPath = line.Substring(line.IndexOf('=') + 1).Trim();

                // Resolve relative paths
                if (!Path.IsPathRooted(trackPath))
                {
                    trackPath = Path.Combine(basePath, trackPath);
                }

                if (File.Exists(trackPath))
                {
                    filePaths.Add(trackPath);
                }
            }
        }

        // Extract metadata
        var tracks = await _metadataService.ExtractMetadataBatchAsync(filePaths, null, cancellationToken);
        playlist.AddRange(tracks);

        // DEBUG: Log PLS loaded
        Debug.WriteLine($"[PlaylistService] Loaded PLS with {playlist.Count} tracks");
        _logger.LogInformation("Loaded PLS playlist with {Count} tracks", playlist.Count);

        return playlist;
    }

    /// <summary>
    /// Saves the active playlist to a PLS file
    /// </summary>
    public async Task SavePLSAsync(string filePath, CancellationToken cancellationToken = default)
    {
        // DEBUG: Log PLS saving
        Debug.WriteLine($"[PlaylistService] Saving PLS: {filePath}");
        _logger.LogInformation("Saving PLS playlist: {Path}", filePath);

        var sb = new StringBuilder();
        sb.AppendLine("[playlist]");
        sb.AppendLine($"PlaylistName={_activePlaylist.Name}");

        for (int i = 0; i < _activePlaylist.Items.Count; i++)
        {
            var track = _activePlaylist.Items[i];
            var num = i + 1;

            sb.AppendLine($"File{num}={track.FilePath}");
            sb.AppendLine($"Title{num}={track.Artist} - {track.Title}");
            sb.AppendLine($"Length{num}={(int)track.Duration.TotalSeconds}");
        }

        sb.AppendLine($"NumberOfEntries={_activePlaylist.Count}");
        sb.AppendLine("Version=2");

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8, cancellationToken);

        // DEBUG: Log PLS saved
        Debug.WriteLine($"[PlaylistService] Saved PLS with {_activePlaylist.Count} tracks");
        _logger.LogInformation("Saved PLS playlist with {Count} tracks", _activePlaylist.Count);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Checks if a file is a supported audio format
    /// </summary>
    private static bool IsAudioFile(string filePath)
    {
        var extension = Path.GetExtension(filePath)?.ToLowerInvariant();
        return !string.IsNullOrEmpty(extension) && AudioExtensions.Contains(extension);
    }

    /// <summary>
    /// Raises the playlist modified event
    /// </summary>
    private void RaisePlaylistModified()
    {
        PlaylistChanged?.Invoke(this, new PlaylistChangedEventArgs
        {
            NewPlaylist = _activePlaylist,
            ChangeType = PlaylistChangeType.Modified
        });
    }

    #endregion
}
