using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerOffertePage : ContentView
{
	public SellerOffertePage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}