using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentAccess;

public partial class StudentOtpPage : ContentPage
{
	public StudentOtpPage(StudentSignUpVM viewModel)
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

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is StudentSignUpVM viewModel)
        {
            viewModel.StartOtpTimer();
        }
    }

    private void OnOtpBorderTapped(object sender, TappedEventArgs e)
    {
        HiddenEntry?.Focus();
    }
}