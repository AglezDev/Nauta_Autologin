using NautaAutoLogin.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace NautaAutoLogin.Views;

public partial class NetworkPage : ContentPage
{
    private Label? _ipLabel;
    private Label? _gatewayLabel;
    
	public NetworkPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		// Actualizar información de red al aparecer
		if (BindingContext is MainViewModel vm)
		{
			vm.UpdateNetworkInfo();
			await UpdateNetworkDetailsAsync();
		}
	}

	private async Task UpdateNetworkDetailsAsync()
	{
		try
		{
			// Obtener IP usando ipconfig en Windows
			var startInfo = new System.Diagnostics.ProcessStartInfo
			{
				FileName = "ipconfig",
				Arguments = "/all",
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};

			using var process = System.Diagnostics.Process.Start(startInfo);
			if (process != null)
			{
				var output = await process.StandardOutput.ReadToEndAsync();
				await process.WaitForExitAsync();

				// Buscar IP y Gateway en la salida
				var lines = output.Split('\n');
				string? ip = null;
				string? gateway = null;

				foreach (var line in lines)
				{
					if (line.Contains("IPv4", StringComparison.OrdinalIgnoreCase) && ip == null)
					{
						var match = System.Text.RegularExpressions.Regex.Match(line, @"\d+\.\d+\.\d+\.\d+");
						if (match.Success)
							ip = match.Value;
					}

					if ((line.Contains("Default Gateway", StringComparison.OrdinalIgnoreCase) ||
					     line.Contains("Puerta de enlace", StringComparison.OrdinalIgnoreCase)) && gateway == null)
					{
						var match = System.Text.RegularExpressions.Regex.Match(line, @"\d+\.\d+\.\d+\.\d+");
						if (match.Success)
							gateway = match.Value;
					}
				}

				_ipLabel ??= this.FindByName<Label>("IpLabel");
				_gatewayLabel ??= this.FindByName<Label>("GatewayLabel");
				_ipLabel.Text = ip ?? "No encontrada";
				_gatewayLabel.Text = gateway ?? "No encontrado";
			}
		}
		catch (Exception ex)
		{
			_ipLabel ??= this.FindByName<Label>("IpLabel");
			_gatewayLabel ??= this.FindByName<Label>("GatewayLabel");
			_ipLabel.Text = "Error al obtener";
			_gatewayLabel.Text = "Error al obtener";
			
			if (BindingContext is MainViewModel vm)
			{
				vm.AddNotification($"Error al obtener información de red: {ex.Message}", "error");
			}
		}
	}
}