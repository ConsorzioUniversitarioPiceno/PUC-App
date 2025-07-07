using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteAccess;

public partial class EnteRegistrationPage : ContentPage
{
	public EnteRegistrationPage(EnteSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}