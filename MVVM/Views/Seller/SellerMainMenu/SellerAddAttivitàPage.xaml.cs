using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerAddAttivitàPage : ContentPage
{
	public SellerAddAttivitàPage(SellerAttivitàVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}