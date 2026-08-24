using ERP.Adega.Mobile.ViewModels;
namespace ERP.Adega.Mobile.Views;
public partial class VendasListPage : ContentPage
{
    private readonly VendasListViewModel _vm;
    public VendasListPage(VendasListViewModel vm) { InitializeComponent(); BindingContext = _vm = vm; }
    protected override void OnAppearing() { base.OnAppearing(); _ = _vm.CarregarCommand.ExecuteAsync(null); }
}
