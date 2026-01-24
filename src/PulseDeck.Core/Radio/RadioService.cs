using System.Diagnostics;
using System.Text.Json;
using PulseDeck.Core.Audio;
using PulseDeck.Core.Models;

namespace PulseDeck.Core.Radio;

/// <summary>
/// Internet radio streaming service with ICY metadata support.
/// Delegates audio playback to the main AudioService for unified audio output.
/// </summary>
public class RadioService : IRadioService
{
    private readonly IAudioService _audioService;
    private readonly List<RadioStation> _favorites = new();
    private IcyMetadataReader? _icyReader;
    private CancellationTokenSource? _cts;
    private RadioState _state = RadioState.Disconnected;
    private RadioStation? _currentStation;
    private bool _disposed;

    public event EventHandler<RadioStateEventArgs>? StateChanged;
    public event EventHandler<RadioMetadataEventArgs>? MetadataReceived;

    /// <summary>
    /// Creates a new RadioService that uses the main AudioService for playback
    /// </summary>
    public RadioService(IAudioService audioService)
    {
        _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        
        // Subscribe to AudioService events to track playback state
        _audioService.PlaybackStateChanged += OnAudioServiceStateChanged;
        _audioService.ErrorOccurred += OnAudioServiceError;
        
        Debug.WriteLine("[RadioService] Initialized with AudioService integration");
    }

    public RadioState State
    {
        get => _state;
        private set
        {
            if (_state == value) return;
            var oldState = _state;
            _state = value;
            Debug.WriteLine($"[RadioService] State changed: {oldState} -> {value}");
            StateChanged?.Invoke(this, new RadioStateEventArgs(value));
        }
    }

    public RadioStation? CurrentStation => _currentStation;
    public int BufferLevel { get; private set; }
    public IReadOnlyList<RadioStation> Favorites => _favorites.AsReadOnly();

    /// <summary>
    /// Volume is now controlled through the main AudioService
    /// </summary>
    public float Volume
    {
        get => _audioService.Volume;
        set => _audioService.Volume = value;
    }

    public Task ConnectAsync(string url, CancellationToken ct = default)
    {
        var station = new RadioStation(Guid.NewGuid(), "Custom Station", url);
        return ConnectAsync(station, ct);
    }

    public async Task ConnectAsync(RadioStation station, CancellationToken ct = default)
    {
        Debug.WriteLine($"[RadioService] ConnectAsync called for: {station.StreamUrl}");
        Disconnect();
        _currentStation = station;
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);

        try
        {
            State = RadioState.Connecting;

            // Start ICY metadata reader for Shoutcast/Icecast metadata (non-blocking)
            _ = StartIcyReaderAsync(station.StreamUrl, _cts.Token);

            Debug.WriteLine($"[RadioService] Delegating playback to AudioService...");
            State = RadioState.Buffering;
            
            // Use the main AudioService for playback - this is the key change!
            // AudioService uses the same audio pipeline that works for local files
            await _audioService.LoadStreamUrlAsync(station.StreamUrl, station.Name, ct);
            
            State = RadioState.Playing;
            Debug.WriteLine($"[RadioService] SUCCESS - Radio playing through AudioService!");

            // Update station info from ICY headers
            if (_icyReader != null)
            {
                _currentStation = station with
                {
                    Name = _icyReader.StationName ?? station.Name,
                    Genre = _icyReader.Genre ?? station.Genre,
                    Bitrate = _icyReader.Bitrate ?? station.Bitrate
                };
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[RadioService] Connection error: {ex.Message}");
            Debug.WriteLine($"[RadioService] Stack trace: {ex.StackTrace}");
            State = RadioState.Error;
            StateChanged?.Invoke(this, new RadioStateEventArgs(RadioState.Error, ex.Message));
        }
    }
    
    private void OnAudioServiceStateChanged(object? sender, PlaybackStateChangedEventArgs e)
    {
        // Only update our state if we're currently streaming
        if (_currentStation == null) return;
        
        Debug.WriteLine($"[RadioService] AudioService state changed: {e.NewStatus}");
        
        State = e.NewStatus switch
        {
            PlaybackStatus.Playing => RadioState.Playing,
            PlaybackStatus.Stopped => RadioState.Disconnected,
            PlaybackStatus.Paused => RadioState.Buffering, // Treat pause as buffering for radio
            _ => State
        };
    }
    
    private void OnAudioServiceError(object? sender, AudioErrorEventArgs e)
    {
        if (_currentStation == null) return;
        
        Debug.WriteLine($"[RadioService] AudioService error: {e.Message}");
        State = RadioState.Error;
        StateChanged?.Invoke(this, new RadioStateEventArgs(RadioState.Error, e.Message));
    }

    private async Task StartIcyReaderAsync(string url, CancellationToken ct)
    {
        try
        {
            _icyReader = new IcyMetadataReader(url);
            _icyReader.MetadataReceived += OnIcyMetadata;
            _icyReader.ErrorOccurred += (_, ex) =>
            {
                // ICY errors are non-fatal - stream continues without metadata
                System.Diagnostics.Debug.WriteLine($"ICY error: {ex.Message}");
            };

            // Connect with short timeout - metadata is optional
            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(ct, timeoutCts.Token);

            try
            {
                await _icyReader.ConnectAsync(linkedCts.Token);
            }
            catch
            {
                // ICY connection failed - continue without metadata
                _icyReader.Dispose();
                _icyReader = null;
            }
        }
        catch
        {
            _icyReader?.Dispose();
            _icyReader = null;
        }
    }

    private void OnIcyMetadata(object? sender, IcyMetadataEventArgs e)
    {
        if (_currentStation != null)
        {
            _currentStation.CurrentTitle = e.Title;
            _currentStation.CurrentArtist = e.Artist;
        }

        MetadataReceived?.Invoke(this, new RadioMetadataEventArgs(e.Title, e.Artist, e.RawMetadata));
    }

    public void Disconnect()
    {
        Debug.WriteLine("[RadioService] Disconnect called");
        _cts?.Cancel();

        // Stop the AudioService if we were streaming
        if (_currentStation != null)
        {
            _audioService.Stop();
        }

        if (_icyReader != null)
        {
            _icyReader.MetadataReceived -= OnIcyMetadata;
            _icyReader.Dispose();
            _icyReader = null;
        }

        _cts?.Dispose();
        _cts = null;
        _currentStation = null;
        BufferLevel = 0;
        State = RadioState.Disconnected;
    }

    public void AddFavorite(RadioStation station)
    {
        if (_favorites.Any(f => f.Id == station.Id)) return;
        _favorites.Add(station with { IsFavorite = true });
    }

    public void RemoveFavorite(Guid id)
    {
        _favorites.RemoveAll(f => f.Id == id);
    }

    public async Task SaveFavoritesAsync(string path)
    {
        var json = JsonSerializer.Serialize(_favorites, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(path, json);
    }

    public async Task LoadFavoritesAsync(string path)
    {
        if (!File.Exists(path)) return;

        try
        {
            var json = await File.ReadAllTextAsync(path);
            var loaded = JsonSerializer.Deserialize<List<RadioStation>>(json);
            if (loaded != null)
            {
                _favorites.Clear();
                _favorites.AddRange(loaded);
            }
        }
        catch
        {
            // Ignore corrupted favorites file
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        
        // Unsubscribe from AudioService events
        _audioService.PlaybackStateChanged -= OnAudioServiceStateChanged;
        _audioService.ErrorOccurred -= OnAudioServiceError;
        
        Disconnect();
        GC.SuppressFinalize(this);
    }
}
