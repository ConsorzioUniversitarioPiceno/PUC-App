using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerNotifichePage : ContentView
{
	public SellerNotifichePage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}