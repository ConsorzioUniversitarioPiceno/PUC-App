using AndroidX.Lifecycle;
using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentAccess;

public partial class StudentInformativaPage : ContentPage
{
	public StudentInformativaPage(StudentSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is StudentSignUpVM viewModel)
        {
            viewModel.GoToLogin();
        }

        return true;
    }
}