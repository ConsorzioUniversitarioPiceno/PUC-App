using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerOffertaDetailPage : ContentPage
{
	public SellerOffertaDetailPage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}