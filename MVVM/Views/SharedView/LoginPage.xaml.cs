using PUC.MVVM.ViewModels.SharedViewModels;

namespace PUC.MVVM.Views.SharedView;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}