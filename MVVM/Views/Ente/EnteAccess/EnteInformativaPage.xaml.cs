using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteAccess;

public partial class EnteInformativaPage : ContentPage
{
	public EnteInformativaPage(EnteSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnteSignUpVM viewModel)
        {
            await viewModel.Load_Informativa();
        }
    }
}