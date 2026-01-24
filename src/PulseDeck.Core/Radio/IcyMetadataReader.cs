using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace PulseDeck.Core.Radio;

/// <summary>
/// Reads ICY metadata from Shoutcast/Icecast streams.
/// ICY protocol sends metadata inline with audio data at regular intervals.
/// </summary>
public partial class IcyMetadataReader : IDisposable
{
    private readonly string _url;
    private TcpClient? _client;
    private NetworkStream? _stream;
    private CancellationTokenSource? _cts;
    private int _metaInterval;
    private bool _disposed;

    public event EventHandler<IcyMetadataEventArgs>? MetadataReceived;
    public event EventHandler<byte[]>? AudioDataReceived;
    public event EventHandler<Exception>? ErrorOccurred;

    public bool IsConnected => _client?.Connected ?? false;
    public string? StationName { get; private set; }
    public string? Genre { get; private set; }
    public int? Bitrate { get; private set; }

    public IcyMetadataReader(string url)
    {
        _url = url;
    }

    public async Task ConnectAsync(CancellationToken ct = default)
    {
        var uri = new Uri(_url);
        var host = uri.Host;
        var port = uri.Port > 0 ? uri.Port : 80;
        var path = string.IsNullOrEmpty(uri.PathAndQuery) ? "/" : uri.PathAndQuery;

        _client = new TcpClient();
        await _client.ConnectAsync(host, port, ct);
        _stream = _client.GetStream();

        // Send ICY-aware HTTP request
        var request = $"GET {path} HTTP/1.0\r\n" +
                      $"Host: {host}\r\n" +
                      "Icy-MetaData: 1\r\n" +
                      "User-Agent: PulseDeck/1.1\r\n" +
                      "Accept: */*\r\n" +
                      "Connection: close\r\n\r\n";

        var requestBytes = Encoding.ASCII.GetBytes(request);
        await _stream.WriteAsync(requestBytes, ct);

        // Read response headers
        var headers = await ReadHeadersAsync(ct);
        ParseHeaders(headers);

        // Start reading data
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        _ = ReadStreamLoopAsync(_cts.Token);
    }

    private async Task<string> ReadHeadersAsync(CancellationToken ct)
    {
        var sb = new StringBuilder();
        var buffer = new byte[1];
        var crlfCount = 0;

        while (crlfCount < 4)
        {
            var read = await _stream!.ReadAsync(buffer.AsMemory(0, 1), ct);
            if (read == 0) break;

            var c = (char)buffer[0];
            sb.Append(c);

            if (c == '\r' || c == '\n')
                crlfCount++;
            else
                crlfCount = 0;
        }

        return sb.ToString();
    }

    private void ParseHeaders(string headers)
    {
        foreach (var line in headers.Split("\r\n", StringSplitOptions.RemoveEmptyEntries))
        {
            var colonIdx = line.IndexOf(':');
            if (colonIdx <= 0) continue;

            var key = line[..colonIdx].Trim().ToLowerInvariant();
            var value = line[(colonIdx + 1)..].Trim();

            switch (key)
            {
                case "icy-metaint":
                    _metaInterval = int.TryParse(value, out var interval) ? interval : 0;
                    break;
                case "icy-name":
                    StationName = value;
                    break;
                case "icy-genre":
                    Genre = value;
                    break;
                case "icy-br":
                    Bitrate = int.TryParse(value, out var br) ? br : null;
                    break;
            }
        }
    }

    private async Task ReadStreamLoopAsync(CancellationToken ct)
    {
        try
        {
            var audioBuffer = new byte[_metaInterval > 0 ? _metaInterval : 16384];
            var audioPos = 0;

            while (!ct.IsCancellationRequested && _stream != null)
            {
                if (_metaInterval > 0)
                {
                    // Read audio data up to metadata interval
                    var toRead = _metaInterval - audioPos;
                    if (toRead > 0)
                    {
                        var read = await _stream.ReadAsync(audioBuffer.AsMemory(audioPos, toRead), ct);
                        if (read == 0) break;
                        audioPos += read;
                    }

                    if (audioPos >= _metaInterval)
                    {
                        // Emit audio data
                        AudioDataReceived?.Invoke(this, audioBuffer[.._metaInterval]);
                        audioPos = 0;

                        // Read metadata length byte
                        var lenBuf = new byte[1];
                        if (await _stream.ReadAsync(lenBuf.AsMemory(), ct) == 0) break;

                        var metaLen = lenBuf[0] * 16;
                        if (metaLen > 0)
                        {
                            var metaBuf = new byte[metaLen];
                            var metaRead = 0;
                            while (metaRead < metaLen)
                            {
                                var r = await _stream.ReadAsync(metaBuf.AsMemory(metaRead, metaLen - metaRead), ct);
                                if (r == 0) break;
                                metaRead += r;
                            }

                            var metadata = Encoding.UTF8.GetString(metaBuf).TrimEnd('\0');
                            if (!string.IsNullOrEmpty(metadata))
                                ParseMetadata(metadata);
                        }
                    }
                }
                else
                {
                    // No metadata interval - just pass through audio
                    var read = await _stream.ReadAsync(audioBuffer, ct);
                    if (read == 0) break;
                    AudioDataReceived?.Invoke(this, audioBuffer[..read]);
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke(this, ex);
        }
    }

    private void ParseMetadata(string metadata)
    {
        // ICY metadata format: StreamTitle='Artist - Title';StreamUrl='...';
        var match = StreamTitleRegex().Match(metadata);
        if (!match.Success) return;

        var streamTitle = match.Groups[1].Value;
        var artist = "";
        var title = streamTitle;

        // Try to split "Artist - Title"
        var dashIdx = streamTitle.IndexOf(" - ", StringComparison.Ordinal);
        if (dashIdx > 0)
        {
            artist = streamTitle[..dashIdx];
            title = streamTitle[(dashIdx + 3)..];
        }

        MetadataReceived?.Invoke(this, new IcyMetadataEventArgs(title, artist, metadata));
    }

    [GeneratedRegex(@"StreamTitle='([^']*)'")]
    private static partial Regex StreamTitleRegex();

    public void Disconnect()
    {
        _cts?.Cancel();
        _stream?.Dispose();
        _client?.Dispose();
        _stream = null;
        _client = null;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Disconnect();
        _cts?.Dispose();
        GC.SuppressFinalize(this);
    }
}

public class IcyMetadataEventArgs : EventArgs
{
    public string Title { get; }
    public string Artist { get; }
    public string RawMetadata { get; }

    public IcyMetadataEventArgs(string title, string artist, string raw)
    {
        Title = title;
        Artist = artist;
        RawMetadata = raw;
    }
}
