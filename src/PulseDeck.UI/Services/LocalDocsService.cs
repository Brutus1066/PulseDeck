// ============================================================================
// PulseDeck - Local Documentation Service
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Opens local documentation files from the UI
// ============================================================================

using System.Diagnostics;
using System.IO;

namespace PulseDeck.UI.Services;

/// <summary>
/// Opens documentation files that live in the repository docs folder.
/// </summary>
public sealed class LocalDocsService : ILocalDocsService
{
    /// <inheritdoc />
    public void OpenDocsFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("File name is required.", nameof(fileName));
        }

        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var rootDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", ".."));
        var docsPath = Path.Combine(rootDir, "docs", fileName);

        if (!File.Exists(docsPath))
        {
            throw new FileNotFoundException("Documentation file not found.", docsPath);
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = docsPath,
            UseShellExecute = true
        });
    }
}
