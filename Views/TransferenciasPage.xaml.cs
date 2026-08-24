using ERP.Adega.Mobile.ViewModels;
namespace ERP.Adega.Mobile.Views;
public partial class TransferenciasPage : ContentPage
{
    private readonly TransferenciasViewModel _vm;
    public TransferenciasPage(TransferenciasViewModel vm) { InitializeComponent(); BindingContext = _vm = vm; }
    protected override void OnAppearing() { base.OnAppearing(); _ = _vm.CarregarCommand.ExecuteAsync(null); }
}
