using ERP.Adega.Mobile.ViewModels;
namespace ERP.Adega.Mobile.Views;
public partial class EstoquePage : ContentPage
{
    private readonly EstoqueViewModel _vm;
    public EstoquePage(EstoqueViewModel vm) { InitializeComponent(); BindingContext = _vm = vm; }
    protected override void OnAppearing() { base.OnAppearing(); _ = _vm.CarregarSaldosCommand.ExecuteAsync(null); }
}
