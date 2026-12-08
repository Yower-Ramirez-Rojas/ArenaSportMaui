using Microsoft.Extensions.Logging;
using ArenaSportMaui.Services;
using ArenaSportMaui.ViewModels;
using ArenaSportMaui.Views;

namespace ArenaSportMaui
{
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // 1. Servicio de Base de Datos SQLite (Singleton)
            builder.Services.AddSingleton<DatabaseService>();

            // 2. ViewModels (Transient)
            builder.Services.AddTransient<ReservasViewModel>();
            builder.Services.AddTransient<FormularioReservaViewModel>();
            builder.Services.AddTransient<ClientesViewModel>();

            // 3. Vistas XAML (Transient)
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<ReservasPage>();
            builder.Services.AddTransient<FormularioReservaPage>();
            builder.Services.AddTransient<ClientesPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}