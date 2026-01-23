// ============================================================================
// PulseDeck PRO - Keyboard Shortcuts Window Code-Behind
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Professional keyboard shortcuts reference dialog
// ============================================================================

using System.Windows;
using System.Windows.Input;

namespace PulseDeck.UI.Views;

/// <summary>
/// Keyboard shortcuts reference window
/// </summary>
public partial class ShortcutsWindow : Window
{
    public ShortcutsWindow()
    {
        InitializeComponent();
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
}
