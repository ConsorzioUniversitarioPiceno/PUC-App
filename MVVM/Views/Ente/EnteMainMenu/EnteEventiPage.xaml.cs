using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteEventiPage : ContentView
{
	public EnteEventiPage()
	{
		InitializeComponent();
	}

    private async void OnRemainingItemsThresholdReached(object sender, EventArgs e)
    {
        if (BindingContext is EnteMainMenuVM viewModel)
        {
            await viewModel.LoadEventi_();
        }
    }

    private void Entry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (xMark != null)
        {
            bool visible = e.NewTextValue?.Length > 0;
            xMark.IsVisible = visible;
        }
    }
}