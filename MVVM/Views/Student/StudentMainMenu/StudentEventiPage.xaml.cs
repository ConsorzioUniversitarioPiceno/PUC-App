

using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentEventiPage : ContentView
{
	public StudentEventiPage(StudentMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
	}
    private async void OnRemainingItemsThresholdReached(object sender, EventArgs e)
    {
        if (BindingContext is StudentMainMenuVM viewModel)
        {
            await viewModel.LoadEventiStud_();
        }
    }
}