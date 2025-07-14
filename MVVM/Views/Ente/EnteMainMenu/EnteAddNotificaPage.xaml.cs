using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteAddNotificaPage : ContentPage
{
	public EnteAddNotificaPage(EnteMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.InitilizeAddNotifica();
        }
    }
    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("EnteNotifiche");
        }

        return true;
    }
}