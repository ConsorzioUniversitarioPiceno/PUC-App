using PUC.CustomResult;
using PUC.MVVM.Services.ReCaptcha;
using PUC.MVVM.ViewModels.SharedViewModels;

namespace PUC.MVVM.Views.SharedView;

public partial class SplashScreen : ContentPage
{
    public SplashScreen(SplashScreenVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SplashScreenVM viewModel)
        {
            await viewModel.Init_App();
        }
    }
}   
