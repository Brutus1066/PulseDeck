// ============================================================================
// PulseDeck - Application Entry Point
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Application bootstrapper with DI container setup and logging
// ============================================================================

using System.Diagnostics;
using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PulseDeck.Core.Audio;
using PulseDeck.Core.Plugins;
using PulseDeck.Core.Radio;
using PulseDeck.Core.Services;
using PulseDeck.UI.Services;
using PulseDeck.UI.ViewModels;
using PulseDeck.UI.Views;
using Serilog;

namespace PulseDeck.UI;

/// <summary>
/// Application entry point and DI container configuration
/// </summary>
public partial class App : Application
{
    #region Fields

    /// <summary>
    /// The DI service provider
    /// </summary>
    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// Static reference to the service provider for static access
    /// </summary>
    public static IServiceProvider? Services { get; private set; }

    #endregion

    #region Application Lifecycle

    /// <summary>
    /// Application startup handler
    /// </summary>
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        // Configure logging first
        ConfigureLogging();

        Log.Information("========================================");
        Log.Information("PulseDeck Starting Up");
        Log.Information("Version: 1.1.0");
        Log.Information("========================================");

        try
        {
            // Configure DI container
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
            Services = _serviceProvider;

            Log.Debug("DI container configured successfully");

            try
            {
                var shortcutService = _serviceProvider.GetRequiredService<IShortcutService>();
                if (!shortcutService.DesktopShortcutExists())
                {
                    shortcutService.CreateDesktopShortcut();
                    Log.Information("Desktop shortcut created");
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Unable to create desktop shortcut");
            }

            // Parse command line arguments
            var args = e.Args;
            if (args.Length > 0)
            {
                Log.Information("Command line args: {Args}", string.Join(", ", args));
            }

            // Create and show main window
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

            Log.Information("MainWindow displayed");

            // Initialize theme service after window is shown (Application.Resources is now ready)
            var themeService = _serviceProvider.GetRequiredService<IThemeService>();
            themeService.Initialize();

            // If files were passed as arguments, add them to playlist
            if (args.Length > 0)
            {
                var viewModel = _serviceProvider.GetRequiredService<MainViewModel>();
                _ = viewModel.HandleDroppedFilesAsync(args);
            }
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Fatal error during application startup");
            MessageBox.Show(
                $"Failed to start PulseDeck:\n\n{ex.Message}",
                "PulseDeck Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    /// <summary>
    /// Application exit handler
    /// </summary>
    private void Application_Exit(object sender, ExitEventArgs e)
    {
        Log.Information("PulseDeck shutting down");

        // Dispose of services
        _serviceProvider?.Dispose();

        // Close Serilog
        Log.CloseAndFlush();
    }

    /// <summary>
    /// Global unhandled exception handler
    /// </summary>
    private void Application_DispatcherUnhandledException(
        object sender,
        System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unhandled exception");

        // Show error to user
        MessageBox.Show(
            $"An unexpected error occurred:\n\n{e.Exception.Message}\n\nThe application will continue running.",
            "PulseDeck Error",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);

        // Mark as handled to prevent crash
        e.Handled = true;
    }

    #endregion

    #region Configuration

    /// <summary>
    /// Configures Serilog logging
    /// </summary>
    private static void ConfigureLogging()
    {
        // Get log path (user's AppData folder)
        var logPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PulseDeck",
            "Logs",
            "pulsedeck-.log");

        // Ensure directory exists
        var logDir = Path.GetDirectoryName(logPath);
        if (!string.IsNullOrEmpty(logDir))
        {
            Directory.CreateDirectory(logDir);
        }

        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
#if DEBUG
            .WriteTo.Debug()  // Write to VS Output window in debug mode
#endif
            .WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Debug.WriteLine($"[App] Logging configured. Log file: {logPath}");
    }

    /// <summary>
    /// Configures the DI service container
    /// </summary>
    /// <param name="services">The service collection to configure</param>
    private static void ConfigureServices(IServiceCollection services)
    {
        Debug.WriteLine("[App] Configuring services...");

        // ----------------------------------------
        // Register Core Services
        // ----------------------------------------

        // Audio service (singleton - manages audio hardware)
        services.AddSingleton<IAudioService, AudioService>();
        Debug.WriteLine("[App] Registered: IAudioService -> AudioService");

        // Metadata service (singleton - caches metadata)
        services.AddSingleton<IMetadataService, MetadataService>();
        Debug.WriteLine("[App] Registered: IMetadataService -> MetadataService");

        // Playlist service (singleton - manages playlist state)
        services.AddSingleton<IPlaylistService, PlaylistService>();
        Debug.WriteLine("[App] Registered: IPlaylistService -> PlaylistService");

        // Equalizer service (singleton - DSP processing)
        services.AddSingleton<IEqualizerService, EqualizerService>();
        Debug.WriteLine("[App] Registered: IEqualizerService -> EqualizerService");

        // Theme service (singleton - manages UI themes)
        services.AddSingleton<IThemeService, PulseDeck.UI.Services.ThemeService>();
        Debug.WriteLine("[App] Registered: IThemeService -> ThemeService");

        // Shortcut service (singleton - desktop launcher)
        services.AddSingleton<PulseDeck.UI.Services.IShortcutService, PulseDeck.UI.Services.ShortcutService>();
        Debug.WriteLine("[App] Registered: IShortcutService -> ShortcutService");

        // Local documentation service (singleton - dev kit / theme docs)
        services.AddSingleton<PulseDeck.UI.Services.ILocalDocsService, PulseDeck.UI.Services.LocalDocsService>();
        Debug.WriteLine("[App] Registered: ILocalDocsService -> LocalDocsService");

        // Radio streaming service (singleton - manages radio stream connections)
        services.AddSingleton<IRadioService, RadioService>();
        Debug.WriteLine("[App] Registered: IRadioService -> RadioService");

        // Plugin loader service (singleton - manages DJ plugins)
        services.AddSingleton<IPluginLoader, PluginLoader>();
        Debug.WriteLine("[App] Registered: IPluginLoader -> PluginLoader");

        // ----------------------------------------
        // Register ViewModels
        // ----------------------------------------

        // Main ViewModel (singleton to share state)
        services.AddSingleton<MainViewModel>();
        Debug.WriteLine("[App] Registered: MainViewModel");

        // ----------------------------------------
        // Register Views
        // ----------------------------------------

        // Main window (transient - created new each time)
        services.AddTransient<MainWindow>(sp =>
        {
            var vm = sp.GetRequiredService<MainViewModel>();
            var window = new MainWindow { DataContext = vm };
            return window;
        });
        Debug.WriteLine("[App] Registered: MainWindow");

        // ----------------------------------------
        // Register Logging
        // ----------------------------------------
        services.AddLogging(builder =>
        {
            builder.AddSerilog(dispose: true);
        });
        Debug.WriteLine("[App] Registered: Logging (Serilog)");

        Debug.WriteLine("[App] Service configuration complete");
    }

    #endregion
}
