using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerAddAttivitàPage : ContentPage
{
	public SellerAddAttivitàPage(SellerAttivitàVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SellerAttivitàVM viewModel)
        {
            viewModel.Reset_NewAttività();
            await viewModel.Load_Categories();
        }
    }

    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (BindingContext is SellerAttivitàVM viewModel)
        {
            viewModel.UpdateCategoriaSelezionata(true);
        }
    }
}