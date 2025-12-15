using ShortsAI.MAUI.App.ViewModels;

namespace ShortsAI.MAUI.App.Views;

public partial class HomePage : ContentPage
{
	public HomePage(HomeViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}