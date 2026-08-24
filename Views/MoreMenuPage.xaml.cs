namespace ERP.Adega.Mobile.Views;
public partial class MoreMenuPage : ContentPage
{
    public MoreMenuPage() { InitializeComponent(); }

    private async void OnNavProdutos(object? s, EventArgs e) => await Shell.Current.GoToAsync("produtos");
    private async void OnNavVendas(object? s, EventArgs e) => await Shell.Current.GoToAsync("vendas-lista");
    private async void OnNavCompras(object? s, EventArgs e) => await Shell.Current.GoToAsync("compras");
    private async void OnNavFornecedores(object? s, EventArgs e) => await Shell.Current.GoToAsync("fornecedores");
    private async void OnNavFinanceiro(object? s, EventArgs e) => await Shell.Current.GoToAsync("financeiro");
    private async void OnNavClientes(object? s, EventArgs e) => await Shell.Current.GoToAsync("clientes");
    private async void OnNavReservas(object? s, EventArgs e) => await Shell.Current.GoToAsync("reservas");
    private async void OnNavTransferencias(object? s, EventArgs e) => await Shell.Current.GoToAsync("transferencias");
    private async void OnNavInventario(object? s, EventArgs e) => await Shell.Current.GoToAsync("inventario");
    private async void OnNavNotificacoes(object? s, EventArgs e) => await Shell.Current.GoToAsync("notificacoes");
    private async void OnNavConfiguracoes(object? s, EventArgs e) => await Shell.Current.GoToAsync("configuracoes");
}
