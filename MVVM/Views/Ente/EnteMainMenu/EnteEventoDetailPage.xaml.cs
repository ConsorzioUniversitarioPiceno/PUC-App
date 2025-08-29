using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteEventoDetailPage : ContentPage
{
	public EnteEventoDetailPage(EnteMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.InitializeModEvento();
        }
    }
    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("EnteEventi");
        }

        return true;
    }
}