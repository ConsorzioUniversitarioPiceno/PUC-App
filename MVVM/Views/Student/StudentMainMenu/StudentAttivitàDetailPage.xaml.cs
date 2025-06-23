using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentAttivit‡DetailPage : ContentPage
{
	public StudentAttivit‡DetailPage(StudentMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is StudentMainMenuVM viewModel)
        {
            viewModel.InitializaDetailAttivit‡();
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is StudentMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("StudentHome");
        }

        return true;
    }
}