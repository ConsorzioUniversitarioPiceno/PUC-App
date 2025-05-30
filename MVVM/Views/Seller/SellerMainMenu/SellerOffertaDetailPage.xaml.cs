using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerOffertaDetailPage : ContentPage
{
	public SellerOffertaDetailPage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerMainMenuVM viewModel)
        {
            viewModel.InitilizeModOfferta();
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SellerMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("SellerOfferte");
        }

        return true;
    }
}