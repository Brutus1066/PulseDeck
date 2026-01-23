// ============================================================================
// PulseDeck PRO - About Window Code-Behind
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Professional About dialog with branding and version info
// ============================================================================

using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Input;

namespace PulseDeck.UI.Views;

/// <summary>
/// Professional About dialog for PulseDeck PRO
/// </summary>
public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        
        // Set version from assembly
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = $"Version {version?.Major ?? 1}.{version?.Minor ?? 0}.{version?.Build ?? 0}";
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Website_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://kindware.dev",
                UseShellExecute = true
            });
        }
        catch { /* Ignore browser launch failures */ }
    }

    private void GitHub_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/LAZYFROG-KZ/PulseDeck",
                UseShellExecute = true
            });
        }
        catch { /* Ignore browser launch failures */ }
    }
}
