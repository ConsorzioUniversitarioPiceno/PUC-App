using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteNotificaDetailPage : ContentPage
{
	public EnteNotificaDetailPage(EnteMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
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