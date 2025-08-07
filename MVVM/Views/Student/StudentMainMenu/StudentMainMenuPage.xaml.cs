using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentMainMenuPage : ContentPage
{
	public StudentMainMenuPage(StudentMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is StudentMainMenuVM viewModel)
        {
            await viewModel.Navigate(null);
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is StudentMainMenuVM viewModel)
        {
            viewModel.Navigate("StudentHome");
        }

        return true;
    }
}
