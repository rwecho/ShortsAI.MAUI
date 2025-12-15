using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using MauiIcons.Material;
using MauiIcons.FontAwesome;
using ShortsAI.MAUI.App.ViewModels;
using ShortsAI.MAUI.App.Views;

namespace ShortsAI.MAUI.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.UseMauiCommunityToolkitMediaElement()
			.UseMaterialMauiIcons()
			.UseFontAwesomeMauiIcons()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<HomeViewModel>();
		builder.Services.AddSingleton<HomePage>();

		builder.Services.AddSingleton<ToolsPage>();
		builder.Services.AddSingleton<DiscoverPage>();
		builder.Services.AddSingleton<ProfilePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
