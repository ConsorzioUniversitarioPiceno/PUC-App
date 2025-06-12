using PUC.MVVM.ViewModels.SellerViewModels;
using PUC.MVVM.ViewModels.SharedViewModels;

namespace PUC.MVVM.Views.SharedView;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override bool OnBackButtonPressed()
    {
        return true;
    }
}