using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerAttivitàPage : ContentPage
{
	public SellerAttivitàPage(SellerAttivitàVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerAttivitàVM viewModel)
        {
            await viewModel.Get_Detail_Attività();
            await viewModel.Load_Categories();
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SellerAttivitàVM viewModel)
        {
            viewModel.GoBack_();
        }

        return true;
    }
}