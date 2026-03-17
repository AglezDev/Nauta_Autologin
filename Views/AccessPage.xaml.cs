using NautaAutoLogin.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace NautaAutoLogin.Views;

public partial class AccessPage : ContentPage
{
	public AccessPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		
        if (BindingContext is MainViewModel vm)
        {
            try 
            {
                await vm.InitializeAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Startup Error: {ex}");
            }
        }
	}
}