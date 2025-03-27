using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerAccess;

public partial class SellerRegistrationPage : ContentPage
{
    public SellerRegistrationPage(SellerSignUpVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}