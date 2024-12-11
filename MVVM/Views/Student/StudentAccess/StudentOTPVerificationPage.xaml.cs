namespace PUC.MVVM.Views;

public partial class StudentOTPVerificationPage : ContentPage
{
	public StudentOTPVerificationPage()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        HiddenEntry.Focus(); 
    }
}