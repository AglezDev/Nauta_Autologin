using NautaAutoLogin.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace NautaAutoLogin.Views;

public partial class UserManagementPage : ContentPage
{
	public UserManagementPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}