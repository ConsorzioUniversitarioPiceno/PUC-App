using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerAddOffertaPage : ContentPage
{
    public SellerAddOffertaPage(SellerMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}