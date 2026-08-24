using ERP.Adega.Mobile.ViewModels;
namespace ERP.Adega.Mobile.Views;
public partial class FornecedoresPage : ContentPage
{
    private readonly FornecedoresViewModel _vm;
    public FornecedoresPage(FornecedoresViewModel vm) { InitializeComponent(); BindingContext = _vm = vm; }
    protected override void OnAppearing() { base.OnAppearing(); _ = _vm.CarregarCommand.ExecuteAsync(null); }
}
