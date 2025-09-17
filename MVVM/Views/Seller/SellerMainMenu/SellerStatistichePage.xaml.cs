using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerStatistichePage : ContentView
{
	public SellerStatistichePage()
	{
		InitializeComponent();
        this.Loaded += SellerStatistichePage_Loaded;
    }

    private void SellerStatistichePage_Loaded(object sender, EventArgs e)
    {
        if (BindingContext is SellerMainMenuVM vm)
        {
            _ = vm.AnimateTo(1.0, 1200);
        }
    }

    private void OpenStartDatePicker(object sender, TappedEventArgs e)
    {
        StartDatePicker.Focus();
    }
    private void OpenEndDatePicker(object sender, TappedEventArgs e)
    {
        EndDatePicker.Focus();
    }
}