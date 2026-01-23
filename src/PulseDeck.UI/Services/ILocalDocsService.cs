// ============================================================================
// PulseDeck - Local Documentation Service Interface
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Opens local documentation files from the UI
// ============================================================================

namespace PulseDeck.UI.Services;

/// <summary>
/// Opens local documentation files shipped with the repository.
/// </summary>
public interface ILocalDocsService
{
    /// <summary>
    /// Opens the requested docs file in the system default editor.
    /// </summary>
    /// <param name="fileName">Documentation file name (e.g. THEMES.md).</param>
    void OpenDocsFile(string fileName);
}
