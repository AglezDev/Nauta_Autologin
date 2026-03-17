using Microsoft.Maui.Controls;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Diagnostics;

namespace NautaAutoLogin;

public partial class App : Microsoft.Maui.Controls.Application
{
    private string? _logPath;

    public App(AppShell appShell)
    {
        try
        {
            _logPath = Path.Combine(FileSystem.AppDataDirectory, "startup_debug.log");
            File.WriteAllText(_logPath, $"=== APP STARTING AT {DateTime.Now} ==={Environment.NewLine}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to init log: {ex.Message}");
        }

        Log("App Constructor Start");

        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            Log($"!! FATAL UNHANDLED EXCEPTION !!: {e.ExceptionObject}");
            if (e.ExceptionObject is Exception ex)
            {
                Log($"Stack Trace: {ex.StackTrace}");
            }
        };

        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            Log($"!! UNOBSERVED TASK EXCEPTION !!: {e.Exception}");
            e.SetObserved();
        };

        try
        {
            InitializeComponent();
            Log("InitializeComponent Completed");
        }
        catch (Exception ex)
        {
            Log($"ERROR in InitializeComponent: {ex}");
            throw; // Re-throw to ensure we know it crashed here
        }

        MainPage = appShell;
        Log("MainPage assigned to AppShell.");
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);

        // Configurar tamaño mínimo para escritorio (Windows)
        const double MinWindowWidth = 600;
        const double MinWindowHeight = 500;
        const double DefaultWindowWidth = 900;
        const double DefaultWindowHeight = 650;

        window.MinimumWidth = MinWindowWidth;
        window.MinimumHeight = MinWindowHeight;
        window.Width = DefaultWindowWidth;
        window.Height = DefaultWindowHeight;
        
        // Permitir redimensionar
        window.MaximumWidth = double.PositiveInfinity;
        window.MaximumHeight = double.PositiveInfinity;

        return window;
    }

    private void Log(string message)
    {
        try
        {
            if (string.IsNullOrEmpty(_logPath)) return;
            
            var line = $"{DateTime.Now:HH:mm:ss.fff}: {message}{Environment.NewLine}";
            File.AppendAllText(_logPath, line);
            Debug.WriteLine(line);
            Console.WriteLine(line);
        }
        catch
        {
            // Ignore logging errors
        }
    }
}