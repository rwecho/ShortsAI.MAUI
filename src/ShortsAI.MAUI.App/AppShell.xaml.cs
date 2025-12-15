using ShortsAI.MAUI.App.Views;

namespace ShortsAI.MAUI.App;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
	}

	protected override void OnNavigating(ShellNavigatingEventArgs args)
	{
		base.OnNavigating(args);
	}
}
