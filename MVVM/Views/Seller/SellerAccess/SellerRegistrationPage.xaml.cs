using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerAccess;

public partial class SellerRegistrationPage : ContentPage
{
    public SellerRegistrationPage(SellerSignUpVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerSignUpVM viewModel)
        {
            await viewModel.Load_Categories();
            await viewModel.Load_Promoter();
        }
    }

}