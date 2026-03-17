using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace NautaAutoLogin.WinUI;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : MauiWinUIApplication
{
	/// <summary>
	/// Initializes the singleton application object.  This is the first line of authored code
	/// executed, and as such is the logical equivalent of main() or WinMain().
	/// </summary>
	public App()
	{
		Log("Windows App Constructor Start");
		this.InitializeComponent();

		this.UnhandledException += (s, e) =>
		{
			Log($"!!! WINDOWS NATIVE UNHANDLED EXCEPTION !!!: {e.Exception}");
			// e.Handled = true; // Uncomment to prevent crash if possible, but for now we want to see it
		};
	}

	protected override MauiApp CreateMauiApp() 
	{
		Log("Calling MauiProgram.CreateMauiApp()");
		return MauiProgram.CreateMauiApp();
	}

	protected override void OnLaunched(LaunchActivatedEventArgs args)
	{
		try
		{
			Log("OnLaunched Start");
			base.OnLaunched(args);
			Log("OnLaunched End (base called)");
		}
		catch (Exception ex)
		{
			Log($"ERROR in OnLaunched: {ex}");
			throw;
		}
	}

	private void Log(string message)
	{
		try
		{
			var logPath = System.IO.Path.Combine(Windows.Storage.ApplicationData.Current.LocalFolder.Path, "startup_windows.log");
			var line = $"{DateTime.Now:HH:mm:ss.fff}: {message}{Environment.NewLine}";
			System.IO.File.AppendAllText(logPath, line);
		}
		catch
		{
			// Ignore
		}
	}
}