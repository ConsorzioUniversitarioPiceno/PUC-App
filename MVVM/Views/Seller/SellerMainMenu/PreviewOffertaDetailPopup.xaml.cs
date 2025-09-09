using CommunityToolkit.Maui.Views;
using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class PreviewOffertaDetailPopup : Popup
{
	public PreviewOffertaDetailPopup(SellerAttivit‡VM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}