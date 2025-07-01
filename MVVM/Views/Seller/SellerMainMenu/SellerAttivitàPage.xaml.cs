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
            if (!viewModel.IsSpinnerActive && viewModel.CanGetDetails) {  await viewModel.Get_Detail_Attività(); }

            viewModel.CanGetDetails = true;
           
            await viewModel.Load_Categories();
        }
    }
    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (BindingContext is SellerAttivitàVM viewModel)
        {
            viewModel.UpdateCategoriaSelezionata(false);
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