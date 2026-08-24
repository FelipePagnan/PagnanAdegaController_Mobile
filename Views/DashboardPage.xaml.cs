using ERP.Adega.Mobile.ViewModels;
namespace ERP.Adega.Mobile.Views;
public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _vm;
    public DashboardPage(DashboardViewModel vm) { InitializeComponent(); BindingContext = _vm = vm; }
    protected override void OnAppearing() { base.OnAppearing(); _ = _vm.CarregarCommand.ExecuteAsync(null); }
}
