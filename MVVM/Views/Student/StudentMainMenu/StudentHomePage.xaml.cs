using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentHomePage : ContentView
{
	public StudentHomePage()
	{
		InitializeComponent();
	}

    private async void OnRemainingItemsThresholdReached(object sender, EventArgs e)
    {
        if (BindingContext is StudentMainMenuVM viewModel)
        {
            await viewModel.LoadAttivitàStud_(null);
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