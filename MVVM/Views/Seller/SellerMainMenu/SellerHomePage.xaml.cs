using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerHomePage : ContentView
{
	public SellerHomePage(SellerHomePageVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}