using ERP.Adega.Mobile.ViewModels;
namespace ERP.Adega.Mobile.Views;
public partial class PDVPage : ContentPage
{
    public PDVPage(PDVViewModel vm) { InitializeComponent(); BindingContext = vm; }
}
