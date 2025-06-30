using PUC.MVVM.ViewModels.SellerViewModels;
using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentAccess;

public partial class StudentRegistrationPage : ContentPage
{
	public StudentRegistrationPage(StudentSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is StudentSignUpVM viewModel)
        {
            await viewModel.InitializeStudentSignUp();
        }
    }

    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (BindingContext is StudentSignUpVM viewModel)
        {
            viewModel.EnableUniEmail();
        }
    }

    private async void Entry_Unfocused(object sender, FocusEventArgs e)
    {
        if (BindingContext is StudentSignUpVM viewModel)
        {
            bool isValid = await viewModel.CheckEmail();

            if (!isValid && viewModel.ShouldRefocusEntry)
            {
                Dispatcher.Dispatch(() =>
                {
                    EmailEntry.Focus();
                    EmailEntry.CursorPosition = viewModel.EmailSelectionStart;
                    EmailEntry.SelectionLength = viewModel.EmailSelectionLength;
                });
            }
        }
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