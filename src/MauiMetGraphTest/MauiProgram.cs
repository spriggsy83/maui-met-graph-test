using MauiMetGraphTest.Features.Weather.Pages;
using MauiMetGraphTest.Features.Weather.Services;
using Microsoft.Extensions.Logging;

namespace MauiMetGraphTest;

/// <summary>Application composition root: configures MAUI and feature dependencies.</summary>
public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Feature registrations: one service instance and page/view-model pair are shared for app lifetime.
		builder.Services.AddSingleton<IMetFileService, MetFileService>();
		builder.Services.AddSingleton<MainPageViewModel>();
		builder.Services.AddSingleton<MainPage>();

		return builder.Build();
	}
}
