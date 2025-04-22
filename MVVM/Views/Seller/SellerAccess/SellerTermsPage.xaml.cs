using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerAccess;

public partial class SellerTermsPage : ContentPage
{
    public SellerTermsPage(SellerSignUpVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}