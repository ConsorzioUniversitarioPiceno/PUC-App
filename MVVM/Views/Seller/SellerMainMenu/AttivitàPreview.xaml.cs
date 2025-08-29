using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class AttivitàPreview : ContentPage
{
	public AttivitàPreview(SellerAttivitàVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerAttivitàVM viewModel)
        {
            await viewModel.InitAttivitàPreview();
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is SellerAttivitàVM viewModel)
        {
            viewModel.GoBackSoft_();
        }

        return true;
    }
}