// ============================================================================
// PulseDeck - Base ViewModel
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Base class for all ViewModels with common functionality
// ============================================================================

using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PulseDeck.UI.ViewModels;

/// <summary>
/// Base class for all ViewModels in PulseDeck.
/// Provides common functionality like property change notification.
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    #region Properties

    /// <summary>
    /// Indicates if the ViewModel is currently busy (loading, processing, etc.)
    /// </summary>
    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                // DEBUG: Log busy state change
                Debug.WriteLine($"[{GetType().Name}] IsBusy: {value}");
            }
        }
    }

    /// <summary>
    /// Current status message to display to the user
    /// </summary>
    private string _statusMessage = string.Empty;
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>
    /// Indicates if there's an error condition
    /// </summary>
    private bool _hasError;
    public bool HasError
    {
        get => _hasError;
        set => SetProperty(ref _hasError, value);
    }

    /// <summary>
    /// Current error message
    /// </summary>
    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                HasError = !string.IsNullOrEmpty(value);
            }
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Sets an error message
    /// </summary>
    /// <param name="message">Error message to display</param>
    protected void SetError(string message)
    {
        ErrorMessage = message;
        StatusMessage = message;

        // DEBUG: Log error
        Debug.WriteLine($"[{GetType().Name}] ERROR: {message}");
    }

    /// <summary>
    /// Clears any current error
    /// </summary>
    protected void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }

    /// <summary>
    /// Sets a status message
    /// </summary>
    /// <param name="message">Status message to display</param>
    public void SetStatus(string message)
    {
        StatusMessage = message;

        // DEBUG: Log status
        Debug.WriteLine($"[{GetType().Name}] Status: {message}");
    }

    /// <summary>
    /// Called when the ViewModel is being activated (view shown)
    /// </summary>
    public virtual void OnActivated()
    {
        // DEBUG: Log activation
        Debug.WriteLine($"[{GetType().Name}] Activated");
    }

    /// <summary>
    /// Called when the ViewModel is being deactivated (view hidden)
    /// </summary>
    public virtual void OnDeactivated()
    {
        // DEBUG: Log deactivation
        Debug.WriteLine($"[{GetType().Name}] Deactivated");
    }

    /// <summary>
    /// Cleanup resources when ViewModel is disposed
    /// </summary>
    public virtual void Cleanup()
    {
        // DEBUG: Log cleanup
        Debug.WriteLine($"[{GetType().Name}] Cleanup");
    }

    #endregion
}
