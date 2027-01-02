using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using studentManagement.Data;

namespace studentManagement;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();
		// 1. Build the safe local path for sgms.db inside the OS app data folder
		string dbPath = Path.Combine(FileSystem.AppDataDirectory, "sgms.db");

		// 2. Register AppDbContext with Dependency Injection so Services can use it
		builder.Services.AddDbContext<AppDbContext>(options =>
   		options.UseSqlite($"Data Source={dbPath}"));

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
		var app = builder.Build();

// 3. Auto-create the SQLite database & tables on first launch
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

return app;
	}
}
