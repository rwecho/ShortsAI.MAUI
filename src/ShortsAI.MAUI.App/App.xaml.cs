using Microsoft.Extensions.DependencyInjection;

namespace ShortsAI.MAUI.App;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}