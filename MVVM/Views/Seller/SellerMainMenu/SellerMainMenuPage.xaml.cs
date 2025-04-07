using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerMainMenuPage : ContentPage
{
	public SellerMainMenuPage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}