using NautaAutoLogin.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace NautaAutoLogin.Views;

public partial class SettingsPage : ContentPage
{
	private MainViewModel? _viewModel;

	public SettingsPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// Obtener ViewModel del ServiceProvider si no está asignado
		if (BindingContext == null)
		{
			_viewModel = Handler?.MauiContext?.Services?.GetService<MainViewModel>()
				?? Application.Current?.Handler?.MauiContext?.Services?.GetService<MainViewModel>();

			if (_viewModel != null)
			{
				BindingContext = _viewModel;
			}
		}
	}
}