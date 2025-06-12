using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views;

public partial class StudentTermsPage : ContentPage
{
	public StudentTermsPage(StudentSignUpVM viewModel)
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