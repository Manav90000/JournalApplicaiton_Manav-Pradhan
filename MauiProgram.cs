using Microsoft.Extensions.Logging;
using MudBlazor.Services;
using CommunityToolkit.Maui;
using QuestPDF.Infrastructure;

namespace MindFlow;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
        // Set QuestPDF license
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
            .UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();
        builder.Services.AddMudServices();
        builder.Services.AddSingleton<MindFlow.Services.DatabaseService>();
        builder.Services.AddSingleton<MindFlow.Services.SecurityService>();
        builder.Services.AddSingleton<MindFlow.Services.AppNotificationService>();
        builder.Services.AddSingleton<MindFlow.Services.ExportService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
