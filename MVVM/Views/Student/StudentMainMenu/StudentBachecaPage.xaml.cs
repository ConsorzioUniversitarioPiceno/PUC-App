using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentBachecaPage : ContentPage
{
	public StudentBachecaPage(StudentMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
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