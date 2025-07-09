using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerAddNotificaPage : ContentPage
{
	public SellerAddNotificaPage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerMainMenuVM viewModel)
        {
            viewModel.InitilizeAddNotifica();
        }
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