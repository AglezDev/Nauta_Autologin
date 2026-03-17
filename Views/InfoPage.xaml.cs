using NautaAutoLogin.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace NautaAutoLogin.Views;

public partial class InfoPage : ContentPage
{
	public InfoPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
	}

	private void UpdateInfo_Clicked(object sender, EventArgs e)
	{
		// Actualiza la información mostrada
		if (BindingContext is MainViewModel vm)
		{
			vm.UpdateNetworkInfo(); // Actualiza la información de red
			vm.UpdateInfo(); // Actualiza otra información
		}
	}
}