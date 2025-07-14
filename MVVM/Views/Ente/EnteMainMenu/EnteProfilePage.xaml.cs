using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteProfilePage : ContentPage
{
	public EnteProfilePage(EnteMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is EnteMainMenuVM viewModel)
        {
            if (!viewModel.IsLoading) { await viewModel.LoadEnte_(); }
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("EnteHome");
        }

        return true;
    }

}