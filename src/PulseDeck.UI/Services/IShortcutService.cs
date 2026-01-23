// ============================================================================
// PulseDeck - Shortcut Service Interface
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Abstraction for desktop shortcut creation
// ============================================================================

namespace PulseDeck.UI.Services;

/// <summary>
/// Provides desktop shortcut creation for PulseDeck.
/// </summary>
public interface IShortcutService
{
    /// <summary>
    /// Creates or updates a desktop shortcut for the application.
    /// </summary>
    void CreateDesktopShortcut();

    /// <summary>
    /// Checks if the desktop shortcut already exists.
    /// </summary>
    /// <returns>True if a shortcut exists; otherwise false.</returns>
    bool DesktopShortcutExists();
}
