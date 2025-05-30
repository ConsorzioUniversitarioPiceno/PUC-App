using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerAddOffertaPage : ContentPage
{
    public SellerAddOffertaPage(SellerMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerMainMenuVM viewModel)
        {
            viewModel.InitilizeAddOfferta();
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