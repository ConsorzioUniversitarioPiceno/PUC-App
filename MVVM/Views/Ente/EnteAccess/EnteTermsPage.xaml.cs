using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteAccess;

public partial class EnteTermsPage : ContentPage
{
	public EnteTermsPage(EnteSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnteSignUpVM viewModel)
        {
            await viewModel.Load_Terms();
        }
    }
}