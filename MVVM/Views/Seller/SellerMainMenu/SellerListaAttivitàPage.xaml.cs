using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerListaAttivitàPage : ContentPage
{
	public SellerListaAttivitàPage(SellerAttivitàVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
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