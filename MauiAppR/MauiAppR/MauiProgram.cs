using MauiAppR.Services;
using MauiAppR.ViewModel;
using Microsoft.Extensions.Logging;

namespace MauiAppR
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

            // Base URL dependendo da plataforma
#if ANDROID
            var baseUrl = "https://10.0.2.2:7154/";
#else
            var baseUrl = "https://localhost:7154/";
#endif

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainViewModel>();

            builder.Services.AddTransient<PratosPage>();
            builder.Services.AddTransient<PratosViewModel>();

            builder.Services.AddTransient<CarrinhoPage>();
            builder.Services.AddSingleton<CarrinhoViewModel>();

            builder.Services.AddHttpClient<IPratoService, PratoApiService>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(baseUrl);
            })
#if DEBUG
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
            })
#endif
            ;

            builder.Services.AddHttpClient<IPedidoService, PedidoApiService>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(baseUrl);
            })
#if DEBUG
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
            })
#endif
            ;

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
