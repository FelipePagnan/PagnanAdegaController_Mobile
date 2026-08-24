// ═══════════════════════════════════════════════════════════
// ERP Adega — MauiProgram (DI, HttpClient, Services)
// ═══════════════════════════════════════════════════════════

using CommunityToolkit.Maui;
using ERP.Adega.Mobile.Infrastructure;
using ERP.Adega.Mobile.ViewModels;
using ERP.Adega.Mobile.Views;
using Microsoft.Extensions.Logging;

namespace ERP.Adega.Mobile;

public static class MauiProgram
{
    // URL base da API — alterar conforme ambiente
    private const string ApiBaseUrl = "https://localhost:7001";

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // ── Infrastructure ──────────────────────────────────
        builder.Services.AddSingleton<TokenStorage>();
        builder.Services.AddSingleton<LocalCacheDb>();

        builder.Services.AddHttpClient<ApiClient>(client =>
        {
            client.BaseAddress = new Uri(ApiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // ── ViewModels ──────────────────────────────────────
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<PDVViewModel>();
        builder.Services.AddTransient<EstoqueViewModel>();
        builder.Services.AddTransient<ProdutosViewModel>();
        builder.Services.AddTransient<VendasListViewModel>();
        builder.Services.AddTransient<ComprasViewModel>();
        builder.Services.AddTransient<FornecedoresViewModel>();
        builder.Services.AddTransient<FinanceiroViewModel>();
        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<ReservasViewModel>();
        builder.Services.AddTransient<TransferenciasViewModel>();
        builder.Services.AddTransient<InventarioViewModel>();
        builder.Services.AddTransient<NotificacoesViewModel>();
        builder.Services.AddTransient<ConfiguracoesViewModel>();

        // ── Views ───────────────────────────────────────────
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<PDVPage>();
        builder.Services.AddTransient<EstoquePage>();
        builder.Services.AddTransient<MoreMenuPage>();
        builder.Services.AddTransient<ProdutosPage>();
        builder.Services.AddTransient<VendasListPage>();
        builder.Services.AddTransient<ComprasPage>();
        builder.Services.AddTransient<FornecedoresPage>();
        builder.Services.AddTransient<FinanceiroPage>();
        builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<ReservasPage>();
        builder.Services.AddTransient<TransferenciasPage>();
        builder.Services.AddTransient<InventarioPage>();
        builder.Services.AddTransient<NotificacoesPage>();
        builder.Services.AddTransient<ConfiguracoesPage>();

        return builder.Build();
    }
}
