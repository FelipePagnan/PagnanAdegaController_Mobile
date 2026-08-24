using ERP.Adega.Mobile.ViewModels;
namespace ERP.Adega.Mobile.Views;
public partial class FinanceiroPage : ContentPage
{
    private readonly FinanceiroViewModel _vm;
    public FinanceiroPage(FinanceiroViewModel vm) { InitializeComponent(); BindingContext = _vm = vm; }
    protected override void OnAppearing() { base.OnAppearing(); _ = _vm.CarregarCommand.ExecuteAsync(null); }
}
