using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerAccess;

public partial class SellerInformativaPage : ContentPage
{
	public SellerInformativaPage(SellerSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerSignUpVM viewModel)
        {
            await viewModel.Load_Informativa();
        }
    }
}