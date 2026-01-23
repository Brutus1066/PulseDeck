// ============================================================================
// PulseDeck - Equalizer Service Interface
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Interface for 10-band audio equalizer with presets
// ============================================================================

namespace PulseDeck.Core.Audio;

/// <summary>
/// Interface for audio equalizer functionality
/// Provides 10-band EQ with presets and real-time adjustment
/// </summary>
public interface IEqualizerService
{
    #region Properties

    /// <summary>
    /// Whether the equalizer is enabled
    /// </summary>
    bool IsEnabled { get; set; }

    /// <summary>
    /// Current gain values for each of the 10 bands (-12dB to +12dB)
    /// Bands: 31Hz, 63Hz, 125Hz, 250Hz, 500Hz, 1kHz, 2kHz, 4kHz, 8kHz, 16kHz
    /// </summary>
    float[] BandGains { get; }

    /// <summary>
    /// Preamp gain (-12dB to +12dB)
    /// </summary>
    float PreampGain { get; set; }

    /// <summary>
    /// Name of the currently active preset (null if custom)
    /// </summary>
    string? CurrentPresetName { get; }

    /// <summary>
    /// Available preset names
    /// </summary>
    IReadOnlyList<string> PresetNames { get; }

    /// <summary>
    /// Center frequencies for each band in Hz
    /// </summary>
    IReadOnlyList<int> BandFrequencies { get; }

    #endregion

    #region Events

    /// <summary>
    /// Raised when any EQ setting changes
    /// </summary>
    event EventHandler<EqualizerChangedEventArgs>? EqualizerChanged;

    #endregion

    #region Methods

    /// <summary>
    /// Sets the gain for a specific band
    /// </summary>
    /// <param name="bandIndex">Band index (0-9)</param>
    /// <param name="gainDb">Gain in dB (-12 to +12)</param>
    void SetBandGain(int bandIndex, float gainDb);

    /// <summary>
    /// Sets all band gains at once
    /// </summary>
    /// <param name="gains">Array of 10 gain values in dB</param>
    void SetAllBandGains(float[] gains);

    /// <summary>
    /// Applies a preset by name
    /// </summary>
    /// <param name="presetName">Name of the preset to apply</param>
    void ApplyPreset(string presetName);

    /// <summary>
    /// Resets all bands to flat (0dB)
    /// </summary>
    void Reset();

    /// <summary>
    /// Saves the current settings as a custom preset
    /// </summary>
    /// <param name="presetName">Name for the new preset</param>
    void SaveCustomPreset(string presetName);

    /// <summary>
    /// Deletes a custom preset
    /// </summary>
    /// <param name="presetName">Name of the preset to delete</param>
    void DeleteCustomPreset(string presetName);

    #endregion
}

/// <summary>
/// Event args for equalizer changes
/// </summary>
public class EqualizerChangedEventArgs : EventArgs
{
    /// <summary>
    /// Whether the EQ is now enabled
    /// </summary>
    public bool IsEnabled { get; init; }

    /// <summary>
    /// Current band gains
    /// </summary>
    public float[] BandGains { get; init; } = Array.Empty<float>();

    /// <summary>
    /// Current preamp gain
    /// </summary>
    public float PreampGain { get; init; }

    /// <summary>
    /// Name of current preset (null if custom)
    /// </summary>
    public string? PresetName { get; init; }
}

/// <summary>
/// Built-in EQ preset definitions
/// </summary>
public static class EqualizerPresets
{
    /// <summary>
    /// Flat - no EQ adjustment
    /// </summary>
    public static readonly float[] Flat = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    /// <summary>
    /// Rock - emphasized mids and highs
    /// </summary>
    public static readonly float[] Rock = { 5, 4, 3, 1, -1, 1, 3, 5, 6, 6 };

    /// <summary>
    /// Pop - balanced with slight bass and treble boost
    /// </summary>
    public static readonly float[] Pop = { 1, 3, 4, 3, 1, 0, 1, 2, 3, 3 };

    /// <summary>
    /// Jazz - warm mids, smooth highs
    /// </summary>
    public static readonly float[] Jazz = { 3, 2, 1, 2, -1, -1, 0, 1, 2, 3 };

    /// <summary>
    /// Classical - wide dynamic range, natural sound
    /// </summary>
    public static readonly float[] Classical = { 4, 3, 2, 1, -1, -1, 0, 2, 3, 4 };

    /// <summary>
    /// Bass Boost - heavy low-end emphasis
    /// </summary>
    public static readonly float[] BassBoost = { 8, 7, 6, 4, 1, 0, 0, 0, 0, 0 };

    /// <summary>
    /// Treble Boost - crisp high-end emphasis
    /// </summary>
    public static readonly float[] TrebleBoost = { 0, 0, 0, 0, 1, 2, 4, 6, 8, 9 };

    /// <summary>
    /// Vocal - emphasizes vocal frequencies
    /// </summary>
    public static readonly float[] Vocal = { -2, -1, 0, 3, 5, 5, 3, 1, 0, -1 };

    /// <summary>
    /// Electronic - punchy bass, crisp highs
    /// </summary>
    public static readonly float[] Electronic = { 6, 5, 3, 0, -2, 1, 2, 4, 5, 6 };

    /// <summary>
    /// Hip-Hop - heavy bass, clear vocals
    /// </summary>
    public static readonly float[] HipHop = { 7, 6, 4, 2, 0, 1, 2, 1, 2, 3 };

    /// <summary>
    /// Acoustic - natural, warm sound
    /// </summary>
    public static readonly float[] Acoustic = { 4, 3, 2, 1, 1, 1, 2, 3, 3, 3 };

    /// <summary>
    /// Loudness - psychoacoustic loudness curve
    /// </summary>
    public static readonly float[] Loudness = { 6, 5, 3, 0, -2, -2, 0, 3, 5, 6 };

    /// <summary>
    /// Dance - club-style sound
    /// </summary>
    public static readonly float[] Dance = { 5, 6, 5, 2, 1, 2, 4, 5, 5, 4 };
}
