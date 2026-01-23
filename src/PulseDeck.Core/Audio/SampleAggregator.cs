// ============================================================================
// PulseDeck - Sample Aggregator for FFT Analysis
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Aggregates audio samples and performs FFT for visualization
// ============================================================================

using System.Diagnostics;
using NAudio.Dsp;
using NAudio.Wave;

// Use NAudio's Complex type for FFT
using Complex = NAudio.Dsp.Complex;

namespace PulseDeck.Core.Audio;

/// <summary>
/// Aggregates audio samples and performs FFT analysis for visualization.
/// Wraps an ISampleProvider and provides FFT data events.
/// </summary>
public class SampleAggregator : ISampleProvider
{
    #region Fields

    private readonly ISampleProvider _source;
    private readonly int _fftLength;
    private readonly Complex[] _fftBuffer;
    private int _fftPos;
    private float _maxValue;
    private float _minValue;

    #endregion

    #region Events

    /// <summary>
    /// Raised when FFT calculation is complete
    /// </summary>
    public event EventHandler<FftEventArgs>? FftCalculated;

    /// <summary>
    /// Raised when max sample value is detected (for VU meters)
    /// </summary>
    public event EventHandler<MaxSampleEventArgs>? MaximumCalculated;

    #endregion

    #region Properties

    /// <summary>
    /// The wave format of the source
    /// </summary>
    public WaveFormat WaveFormat => _source.WaveFormat;

    /// <summary>
    /// Whether to perform FFT calculations
    /// </summary>
    public bool PerformFFT { get; set; }

    /// <summary>
    /// The FFT length (number of samples per FFT)
    /// </summary>
    public int FftLength => _fftLength;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates a new SampleAggregator
    /// </summary>
    /// <param name="source">Source sample provider</param>
    /// <param name="fftLength">FFT length (must be power of 2, default 1024)</param>
    public SampleAggregator(ISampleProvider source, int fftLength = 1024)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));

        // Validate FFT length is power of 2
        if (!IsPowerOfTwo(fftLength))
        {
            throw new ArgumentException("FFT length must be a power of 2", nameof(fftLength));
        }

        _fftLength = fftLength;
        _fftBuffer = new Complex[fftLength];

        // DEBUG: Log initialization
        Debug.WriteLine($"[SampleAggregator] Initialized with FFT length: {fftLength}");
    }

    #endregion

    #region ISampleProvider Implementation

    /// <summary>
    /// Reads samples from the source and performs analysis
    /// </summary>
    public int Read(float[] buffer, int offset, int count)
    {
        // Read from source
        int samplesRead = _source.Read(buffer, offset, count);

        // Process samples for FFT and max value
        for (int n = 0; n < samplesRead; n++)
        {
            float sample = buffer[offset + n];

            // Track max/min for VU meter
            if (sample > _maxValue) _maxValue = sample;
            if (sample < _minValue) _minValue = sample;

            // Add to FFT buffer if enabled
            if (PerformFFT && FftCalculated != null)
            {
                // Apply Hamming window to reduce spectral leakage
                float window = (float)(0.54 - 0.46 * Math.Cos(2 * Math.PI * _fftPos / _fftLength));
                _fftBuffer[_fftPos].X = sample * window;
                _fftBuffer[_fftPos].Y = 0;

                _fftPos++;

                // When buffer is full, perform FFT
                if (_fftPos >= _fftLength)
                {
                    _fftPos = 0;
                    CalculateFft();
                }
            }
        }

        // Raise max sample event periodically
        if (_maxValue > 0 || _minValue < 0)
        {
            MaximumCalculated?.Invoke(this, new MaxSampleEventArgs
            {
                MaxSample = Math.Max(Math.Abs(_maxValue), Math.Abs(_minValue))
            });

            // Reset for next batch
            _maxValue = 0;
            _minValue = 0;
        }

        return samplesRead;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Performs FFT on the current buffer
    /// </summary>
    private void CalculateFft()
    {
        // Perform in-place FFT
        FastFourierTransform.FFT(true, (int)Math.Log2(_fftLength), _fftBuffer);

        // Raise event with results
        FftCalculated?.Invoke(this, new FftEventArgs
        {
            Result = (Complex[])_fftBuffer.Clone()
        });
    }

    /// <summary>
    /// Checks if a number is a power of 2
    /// </summary>
    private static bool IsPowerOfTwo(int n)
    {
        return n > 0 && (n & (n - 1)) == 0;
    }

    #endregion
}

/// <summary>
/// Event args containing FFT results
/// </summary>
public class FftEventArgs : EventArgs
{
    /// <summary>
    /// Complex FFT result array
    /// </summary>
    public Complex[] Result { get; init; } = Array.Empty<Complex>();
}

/// <summary>
/// Event args containing max sample value
/// </summary>
public class MaxSampleEventArgs : EventArgs
{
    /// <summary>
    /// Maximum sample value (0.0 to 1.0)
    /// </summary>
    public float MaxSample { get; init; }
}
