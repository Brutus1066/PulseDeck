// ============================================================================
// PulseDeck - BPM Counter Plugin Example
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: A sample DJ plugin demonstrating the IDjPlugin interface
// ============================================================================

using PulseDeck.Core.Models;
using PulseDeck.Core.Plugins;
using System.Diagnostics;

namespace PulseDeck.Examples.BpmCounter;

/// <summary>
/// Example plugin that detects and displays BPM information for the current track.
/// This demonstrates how to implement a basic DJ plugin for PulseDeck.
/// </summary>
/// <remarks>
/// To create your own plugin:
/// 1. Create a new class library project targeting net9.0-windows
/// 2. Reference PulseDeck.Core
/// 3. Implement IDjPlugin interface
/// 4. Build and place the DLL in the /plugins/ folder
/// </remarks>
public class BpmCounterPlugin : IDjPlugin
{
    private IDjPluginContext? _context;
    private double _currentBpm;
    private bool _isAnalyzing;

    #region IDjPlugin Properties

    /// <inheritdoc/>
    public string Id => "pulsedeck.examples.bpmcounter";

    /// <inheritdoc/>
    public string Name => "BPM Counter";

    /// <inheritdoc/>
    public string Description => "Analyzes and displays track tempo in beats per minute";

    /// <inheritdoc/>
    public string Version => "1.0.0";

    #endregion

    #region IDjPlugin Methods

    /// <inheritdoc/>
    public void Initialize(IDjPluginContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        
        Debug.WriteLine($"[{Name}] Plugin initialized");
        _context.SetStatus($"{Name} v{Version} loaded");
    }

    /// <inheritdoc/>
    public void OnTrackChanged(Track? track)
    {
        if (track == null)
        {
            _currentBpm = 0;
            Debug.WriteLine($"[{Name}] No track loaded");
            return;
        }

        // Start BPM analysis for the new track
        AnalyzeBpm(track);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _isAnalyzing = false;
        Debug.WriteLine($"[{Name}] Plugin disposed");
    }

    #endregion

    #region BPM Analysis

    /// <summary>
    /// Analyzes the BPM of the given track.
    /// This is a simplified example - real BPM detection would use FFT analysis.
    /// </summary>
    private void AnalyzeBpm(Track track)
    {
        if (_isAnalyzing)
        {
            Debug.WriteLine($"[{Name}] Already analyzing, skipping...");
            return;
        }

        _isAnalyzing = true;

        try
        {
            // In a real plugin, you would:
            // 1. Access the audio data via _context.AudioService
            // 2. Perform FFT analysis to detect beats
            // 3. Calculate tempo from beat intervals
            
            // For this example, we'll simulate BPM detection
            // Real implementation would use onset detection algorithms
            
            Debug.WriteLine($"[{Name}] Analyzing: {track.Title}");
            
            // Simulated BPM (replace with actual analysis)
            _currentBpm = EstimateBpmFromMetadata(track);
            
            _context?.SetStatus($"BPM: {_currentBpm:F1}");
            Debug.WriteLine($"[{Name}] Detected BPM: {_currentBpm:F1}");
        }
        finally
        {
            _isAnalyzing = false;
        }
    }

    /// <summary>
    /// Estimates BPM from track metadata or uses a default value.
    /// </summary>
    private static double EstimateBpmFromMetadata(Track track)
    {
        // Check if track already has BPM in metadata
        // This is a placeholder - real implementation would analyze audio
        
        // Common dance music BPM ranges:
        // House: 120-130
        // Techno: 130-150
        // Drum & Bass: 160-180
        // Hip-Hop: 85-115
        
        // Return a simulated value based on track duration
        // (Just for demonstration - not a real BPM algorithm)
        var durationMinutes = track.Duration.TotalMinutes;
        if (durationMinutes < 3)
            return 140.0; // Likely a short, fast track
        else if (durationMinutes < 5)
            return 125.0; // Typical dance track
        else
            return 100.0; // Likely a slower, longer track
    }

    #endregion

    #region Public API

    /// <summary>
    /// Gets the current detected BPM value.
    /// </summary>
    public double CurrentBpm => _currentBpm;

    /// <summary>
    /// Gets whether the plugin is currently analyzing a track.
    /// </summary>
    public bool IsAnalyzing => _isAnalyzing;

    #endregion
}
