using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerAttivitàPage : ContentPage
{
	public SellerAttivitàPage(SellerAttivitàVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}