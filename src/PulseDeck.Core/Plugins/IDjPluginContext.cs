// ============================================================================
// PulseDeck - DJ Plugin Context Contract
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Host services exposed to DJ plugins
// ============================================================================

using PulseDeck.Core.Audio;

namespace PulseDeck.Core.Plugins;

/// <summary>
/// Provides access to host services and runtime signals for DJ plugins.
/// </summary>
public interface IDjPluginContext
{
    /// <summary>
    /// Audio playback service for transport operations.
    /// </summary>
    IAudioService AudioService { get; }

    /// <summary>
    /// Equalizer service for DSP control.
    /// </summary>
    IEqualizerService EqualizerService { get; }

    /// <summary>
    /// Broadcasts status messages to the UI.
    /// </summary>
    /// <param name="message">Status message.</param>
    void SetStatus(string message);
}
