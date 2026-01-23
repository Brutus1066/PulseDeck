// ============================================================================
// PulseDeck - Equalizer Service Implementation
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: 10-band audio equalizer with NAudio BiQuad filters
// ============================================================================

using System.Diagnostics;
using Microsoft.Extensions.Logging;
using NAudio.Dsp;

namespace PulseDeck.Core.Audio;

/// <summary>
/// Implements a 10-band parametric equalizer using NAudio BiQuad filters.
/// Provides real-time audio frequency adjustment with presets.
/// </summary>
public class EqualizerService : IEqualizerService
{
    #region Constants

    // Number of EQ bands
    private const int BandCount = 10;

    // Gain limits in dB
    private const float MinGainDb = -12f;
    private const float MaxGainDb = 12f;

    // Center frequencies for each band (Hz)
    private static readonly int[] Frequencies = { 31, 63, 125, 250, 500, 1000, 2000, 4000, 8000, 16000 };

    // Q factor for each band (bandwidth)
    private const float DefaultQ = 1.4f;

    #endregion

    #region Fields

    private readonly ILogger<EqualizerService> _logger;
    private readonly float[] _bandGains = new float[BandCount];
    private readonly Dictionary<string, float[]> _presets = new();
    private readonly Dictionary<string, float[]> _customPresets = new();
    private readonly object _lock = new();

    private bool _isEnabled = true;
    private float _preampGain = 0f;
    private string? _currentPresetName = "Flat";
    private int _sampleRate = 44100;

    // BiQuad filters for each band (stereo = 2 per band)
    private BiQuadFilter[]? _leftFilters;
    private BiQuadFilter[]? _rightFilters;

    #endregion

    #region Properties

    /// <inheritdoc/>
    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            if (_isEnabled != value)
            {
                _isEnabled = value;
                Debug.WriteLine($"[EqualizerService] Enabled: {value}");
                RaiseEqualizerChanged();
            }
        }
    }

    /// <inheritdoc/>
    public float[] BandGains => _bandGains.ToArray();

    /// <inheritdoc/>
    public float PreampGain
    {
        get => _preampGain;
        set
        {
            var clamped = Math.Clamp(value, MinGainDb, MaxGainDb);
            if (Math.Abs(_preampGain - clamped) > 0.01f)
            {
                _preampGain = clamped;
                _currentPresetName = null; // Custom settings
                Debug.WriteLine($"[EqualizerService] Preamp: {clamped:F1}dB");
                RaiseEqualizerChanged();
            }
        }
    }

    /// <inheritdoc/>
    public string? CurrentPresetName => _currentPresetName;

    /// <inheritdoc/>
    public IReadOnlyList<string> PresetNames => _presets.Keys.Concat(_customPresets.Keys).ToList().AsReadOnly();

    /// <inheritdoc/>
    public IReadOnlyList<int> BandFrequencies => Frequencies.ToList().AsReadOnly();

    #endregion

    #region Events

    /// <inheritdoc/>
    public event EventHandler<EqualizerChangedEventArgs>? EqualizerChanged;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new EqualizerService instance
    /// </summary>
    /// <param name="logger">Logger for diagnostics</param>
    public EqualizerService(ILogger<EqualizerService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Initialize built-in presets
        InitializePresets();

        // Initialize filters
        InitializeFilters();

        // Apply flat preset by default
        ApplyPreset("Flat");

        Debug.WriteLine("[EqualizerService] Initialized with 10-band EQ");
        _logger.LogInformation("EqualizerService initialized");
    }

    #endregion

    #region Public Methods

    /// <inheritdoc/>
    public void SetBandGain(int bandIndex, float gainDb)
    {
        if (bandIndex < 0 || bandIndex >= BandCount)
        {
            Debug.WriteLine($"[EqualizerService] ERROR: Invalid band index {bandIndex}");
            return;
        }

        var clamped = Math.Clamp(gainDb, MinGainDb, MaxGainDb);

        lock (_lock)
        {
            if (Math.Abs(_bandGains[bandIndex] - clamped) > 0.01f)
            {
                _bandGains[bandIndex] = clamped;
                UpdateFilter(bandIndex);
                _currentPresetName = null; // Custom settings
                Debug.WriteLine($"[EqualizerService] Band {bandIndex} ({Frequencies[bandIndex]}Hz): {clamped:F1}dB");
            }
        }

        RaiseEqualizerChanged();
    }

    /// <inheritdoc/>
    public void SetAllBandGains(float[] gains)
    {
        if (gains == null || gains.Length != BandCount)
        {
            Debug.WriteLine($"[EqualizerService] ERROR: Invalid gains array");
            return;
        }

        lock (_lock)
        {
            for (int i = 0; i < BandCount; i++)
            {
                _bandGains[i] = Math.Clamp(gains[i], MinGainDb, MaxGainDb);
                UpdateFilter(i);
            }
            _currentPresetName = null;
        }

        Debug.WriteLine("[EqualizerService] All bands updated");
        RaiseEqualizerChanged();
    }

    /// <inheritdoc/>
    public void ApplyPreset(string presetName)
    {
        float[]? preset = null;

        if (_presets.TryGetValue(presetName, out var builtIn))
        {
            preset = builtIn;
        }
        else if (_customPresets.TryGetValue(presetName, out var custom))
        {
            preset = custom;
        }

        if (preset == null)
        {
            Debug.WriteLine($"[EqualizerService] ERROR: Preset not found: {presetName}");
            return;
        }

        lock (_lock)
        {
            for (int i = 0; i < BandCount && i < preset.Length; i++)
            {
                _bandGains[i] = Math.Clamp(preset[i], MinGainDb, MaxGainDb);
                UpdateFilter(i);
            }
            _currentPresetName = presetName;
        }

        Debug.WriteLine($"[EqualizerService] Applied preset: {presetName}");
        _logger.LogInformation("Applied EQ preset: {Preset}", presetName);
        RaiseEqualizerChanged();
    }

    /// <inheritdoc/>
    public void Reset()
    {
        ApplyPreset("Flat");
        _preampGain = 0f;
        Debug.WriteLine("[EqualizerService] Reset to flat");
    }

    /// <inheritdoc/>
    public void SaveCustomPreset(string presetName)
    {
        if (string.IsNullOrWhiteSpace(presetName))
        {
            Debug.WriteLine("[EqualizerService] ERROR: Empty preset name");
            return;
        }

        lock (_lock)
        {
            _customPresets[presetName] = _bandGains.ToArray();
            _currentPresetName = presetName;
        }

        Debug.WriteLine($"[EqualizerService] Saved custom preset: {presetName}");
        _logger.LogInformation("Saved custom EQ preset: {Preset}", presetName);
        RaiseEqualizerChanged();
    }

    /// <inheritdoc/>
    public void DeleteCustomPreset(string presetName)
    {
        lock (_lock)
        {
            if (_customPresets.Remove(presetName))
            {
                Debug.WriteLine($"[EqualizerService] Deleted preset: {presetName}");
                if (_currentPresetName == presetName)
                {
                    _currentPresetName = null;
                }
            }
        }
    }

    /// <summary>
    /// Processes audio samples through the equalizer
    /// </summary>
    /// <param name="samples">Audio samples to process (interleaved stereo)</param>
    /// <param name="sampleRate">Sample rate of the audio</param>
    public void ProcessSamples(float[] samples, int sampleRate)
    {
        if (!_isEnabled || samples == null || samples.Length == 0)
            return;

        // Update sample rate if changed
        if (_sampleRate != sampleRate)
        {
            _sampleRate = sampleRate;
            InitializeFilters();
            Debug.WriteLine($"[EqualizerService] Sample rate updated: {sampleRate}Hz");
        }

        // Apply preamp
        float preampMultiplier = (float)Math.Pow(10, _preampGain / 20.0);

        lock (_lock)
        {
            // Process stereo interleaved samples
            for (int i = 0; i < samples.Length; i += 2)
            {
                float left = samples[i] * preampMultiplier;
                float right = i + 1 < samples.Length ? samples[i + 1] * preampMultiplier : left;

                // Apply each band's filter
                if (_leftFilters != null && _rightFilters != null)
                {
                    for (int band = 0; band < BandCount; band++)
                    {
                        left = _leftFilters[band].Transform(left);
                        right = _rightFilters[band].Transform(right);
                    }
                }

                // Soft clipping to prevent harsh distortion
                samples[i] = SoftClip(left);
                if (i + 1 < samples.Length)
                    samples[i + 1] = SoftClip(right);
            }
        }
    }

    /// <summary>
    /// Updates the sample rate for filters
    /// </summary>
    /// <param name="sampleRate">New sample rate</param>
    public void UpdateSampleRate(int sampleRate)
    {
        if (_sampleRate != sampleRate)
        {
            _sampleRate = sampleRate;
            InitializeFilters();
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Initializes built-in presets
    /// </summary>
    private void InitializePresets()
    {
        _presets["Flat"] = EqualizerPresets.Flat;
        _presets["Rock"] = EqualizerPresets.Rock;
        _presets["Pop"] = EqualizerPresets.Pop;
        _presets["Jazz"] = EqualizerPresets.Jazz;
        _presets["Classical"] = EqualizerPresets.Classical;
        _presets["Bass Boost"] = EqualizerPresets.BassBoost;
        _presets["Treble Boost"] = EqualizerPresets.TrebleBoost;
        _presets["Vocal"] = EqualizerPresets.Vocal;
        _presets["Electronic"] = EqualizerPresets.Electronic;
        _presets["Hip-Hop"] = EqualizerPresets.HipHop;
        _presets["Acoustic"] = EqualizerPresets.Acoustic;
        _presets["Loudness"] = EqualizerPresets.Loudness;
        _presets["Dance"] = EqualizerPresets.Dance;

        Debug.WriteLine($"[EqualizerService] Loaded {_presets.Count} built-in presets");
    }

    /// <summary>
    /// Initializes BiQuad filters for all bands
    /// </summary>
    private void InitializeFilters()
    {
        lock (_lock)
        {
            _leftFilters = new BiQuadFilter[BandCount];
            _rightFilters = new BiQuadFilter[BandCount];

            for (int i = 0; i < BandCount; i++)
            {
                UpdateFilter(i);
            }
        }

        Debug.WriteLine($"[EqualizerService] Filters initialized for {_sampleRate}Hz");
    }

    /// <summary>
    /// Updates a specific band's filter coefficients
    /// </summary>
    /// <param name="bandIndex">Band to update</param>
    private void UpdateFilter(int bandIndex)
    {
        if (_leftFilters == null || _rightFilters == null)
            return;

        float frequency = Frequencies[bandIndex];
        float gainDb = _bandGains[bandIndex];

        // Create peaking EQ filters
        _leftFilters[bandIndex] = BiQuadFilter.PeakingEQ(_sampleRate, frequency, DefaultQ, gainDb);
        _rightFilters[bandIndex] = BiQuadFilter.PeakingEQ(_sampleRate, frequency, DefaultQ, gainDb);
    }

    /// <summary>
    /// Soft clipping function to prevent harsh distortion
    /// </summary>
    private static float SoftClip(float sample)
    {
        // Tanh-based soft clipping
        if (sample > 1f)
            return (float)Math.Tanh(sample);
        if (sample < -1f)
            return (float)Math.Tanh(sample);
        return sample;
    }

    /// <summary>
    /// Raises the EqualizerChanged event
    /// </summary>
    private void RaiseEqualizerChanged()
    {
        EqualizerChanged?.Invoke(this, new EqualizerChangedEventArgs
        {
            IsEnabled = _isEnabled,
            BandGains = _bandGains.ToArray(),
            PreampGain = _preampGain,
            PresetName = _currentPresetName
        });
    }

    #endregion
}
