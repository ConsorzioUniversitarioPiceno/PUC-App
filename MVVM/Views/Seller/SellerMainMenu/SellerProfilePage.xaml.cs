using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerProfilePage : ContentPage
{
    public SellerProfilePage(SellerProfileVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SellerProfileVM viewModel)
        {
            if (!viewModel.IsSpinnerActive) { await viewModel.LoadSeller_(); }
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SellerProfileVM viewModel)
        {
            viewModel.GoBack_();
        }

        return true;
    }
}