using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerNotificaDetailPage : ContentPage
{
	public SellerNotificaDetailPage(SellerMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SellerMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("SellerNotifiche");
        }

        return true;
    }
}