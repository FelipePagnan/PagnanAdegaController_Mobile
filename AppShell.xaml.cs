namespace ERP.Adega.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Registra rotas para páginas acessíveis via flyout / "Mais"
        Routing.RegisterRoute("produtos", typeof(Views.ProdutosPage));
        Routing.RegisterRoute("vendas-lista", typeof(Views.VendasListPage));
        Routing.RegisterRoute("compras", typeof(Views.ComprasPage));
        Routing.RegisterRoute("fornecedores", typeof(Views.FornecedoresPage));
        Routing.RegisterRoute("financeiro", typeof(Views.FinanceiroPage));
        Routing.RegisterRoute("clientes", typeof(Views.ClientesPage));
        Routing.RegisterRoute("reservas", typeof(Views.ReservasPage));
        Routing.RegisterRoute("transferencias", typeof(Views.TransferenciasPage));
        Routing.RegisterRoute("inventario", typeof(Views.InventarioPage));
        Routing.RegisterRoute("notificacoes", typeof(Views.NotificacoesPage));
        Routing.RegisterRoute("configuracoes", typeof(Views.ConfiguracoesPage));
    }
}
