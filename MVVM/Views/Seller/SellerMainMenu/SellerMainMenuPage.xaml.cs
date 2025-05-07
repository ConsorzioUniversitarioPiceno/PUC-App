using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerMainMenuPage : ContentPage
{
	public SellerMainMenuPage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerMainMenuVM viewModel)
        {
            //await viewModel.Load_Offerte();
            await viewModel.Navigate(null);
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SellerMainMenuVM viewModel)
        {
            viewModel.Navigate("SellerHome");
        }

        return true;
    }
}