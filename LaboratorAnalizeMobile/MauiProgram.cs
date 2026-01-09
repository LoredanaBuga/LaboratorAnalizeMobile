using Microsoft.Extensions.Logging;
using LaboratorAnalizeMobile.Services;
using LaboratorAnalizeMobile.Data;

namespace LaboratorAnalizeMobile
{
    public static class MauiProgram
    {
        public static IServiceProvider Services { get; private set; } = null!;

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "laborator.db3");
            builder.Services.AddSingleton(new LocalDb(dbPath));

            // DB services
            builder.Services.AddSingleton<ITipAnalizaService, SqliteTipAnalizaService>();
            builder.Services.AddSingleton<IPachetAnalizeService, SqlitePachetAnalizeService>();
            builder.Services.AddSingleton<IPacientService, SqlitePacientService>();
            builder.Services.AddSingleton<IProgramareService, SqliteProgramareService>();
            builder.Services.AddSingleton<IBuletinService, SqliteBuletinService>();

            // Auth + notifications
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IUserAccountService, SqliteUserAccountService>();

            builder.Services.AddSingleton<INotificationService, InAppNotificationService>();
            builder.Services.AddSingleton<ProgramareReminderService>();

            // Pages
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<TipAnalizePage>();
            builder.Services.AddTransient<TipAnalizaEditPage>();
            builder.Services.AddTransient<PachetePage>();
            builder.Services.AddTransient<PachetEditPage>();
            builder.Services.AddTransient<ProgramariPage>();
            builder.Services.AddTransient<ProgramareEditPage>();
            builder.Services.AddTransient<BuletinePage>();
            builder.Services.AddTransient<RezultatePage>();
            builder.Services.AddTransient<PacientiPage>();
            builder.Services.AddTransient<PacientEditPage>();
            builder.Services.AddTransient<RegisterPage>();

            builder.Services.AddTransient<App>();

            var app = builder.Build();
            Services = app.Services;

            return app;
        }
    }
}
