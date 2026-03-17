using NautaAutoLogin.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace NautaAutoLogin.Views;

public partial class HistoryPage : ContentPage
{
	public HistoryPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		
        // Siempre refrescar el historial al mostrar la página
        if (BindingContext is MainViewModel vm)
        {
            vm.RefreshHistory();
        }
	}

}