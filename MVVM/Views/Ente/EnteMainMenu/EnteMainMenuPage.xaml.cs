using PUC.MVVM.ViewModels.EnteViewModels;
using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteMainMenuPage : ContentPage
{
	public EnteMainMenuPage(EnteMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnteMainMenuVM viewModel)
        {
            await viewModel.Navigate(null);
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.Navigate("EnteHome");
        }

        return true;
    }
}