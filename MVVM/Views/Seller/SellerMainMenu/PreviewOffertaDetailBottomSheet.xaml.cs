using PUC.MVVM.ViewModels.SellerViewModels;
using The49.Maui.BottomSheet;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class PreviewOffertaDetailBottomSheet : BottomSheet
{
	public PreviewOffertaDetailBottomSheet(SellerAttivit‡VM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}