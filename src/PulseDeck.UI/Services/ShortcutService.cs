// ============================================================================
// PulseDeck - Shortcut Service
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Creates and maintains desktop launcher shortcuts
// ============================================================================

using System.Diagnostics;
using System.IO;
using Microsoft.Extensions.Logging;

namespace PulseDeck.UI.Services;

/// <summary>
/// Creates a desktop shortcut (.lnk) that points to the current PulseDeck executable.
/// </summary>
public sealed class ShortcutService : IShortcutService
{
    private const string ShortcutName = "PulseDeck PRO";

    private readonly ILogger<ShortcutService> _logger;

    /// <summary>
    /// Creates a new instance of <see cref="ShortcutService"/>.
    /// </summary>
    /// <param name="logger">Logger for diagnostic output.</param>
    public ShortcutService(ILogger<ShortcutService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public void CreateDesktopShortcut()
    {
        var exePath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(exePath))
        {
            throw new InvalidOperationException("Unable to determine the executable path.");
        }

        var shortcutPath = GetShortcutPath();
        var workingDir = Path.GetDirectoryName(exePath) ?? Environment.CurrentDirectory;

        try
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null)
            {
                throw new InvalidOperationException("Windows Script Host is unavailable.");
            }

            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = exePath;
            shortcut.WorkingDirectory = workingDir;
            shortcut.WindowStyle = 1;
            shortcut.Description = "PulseDeck PRO - WinAmp-inspired audio player";
            shortcut.IconLocation = exePath;
            shortcut.Save();

            Debug.WriteLine($"[ShortcutService] Desktop shortcut created: {shortcutPath}");
            _logger.LogInformation("Desktop shortcut created at {ShortcutPath}", shortcutPath);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[ShortcutService] Failed to create shortcut: {ex.Message}");
            _logger.LogError(ex, "Failed to create desktop shortcut");
            throw;
        }
    }

    /// <inheritdoc/>
    public bool DesktopShortcutExists()
    {
        var shortcutPath = GetShortcutPath();
        return File.Exists(shortcutPath);
    }

    private static string GetShortcutPath()
    {
        var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        return Path.Combine(desktop, $"{ShortcutName}.lnk");
    }
}
