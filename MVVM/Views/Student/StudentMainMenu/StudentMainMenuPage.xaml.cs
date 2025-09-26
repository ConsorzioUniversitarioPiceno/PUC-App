using PUC.MVVM.Services;
using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentMainMenuPage : ContentPage
{
    private readonly INavigationService navigation;

    public StudentMainMenuPage(StudentMainMenuVM viewModel, INavigationService cNavigation)
    {
        InitializeComponent();
        BindingContext = viewModel;
        navigation = cNavigation;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is StudentMainMenuVM viewModel)
        {
            await viewModel.Navigate(null);
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is StudentMainMenuVM viewModel)
        {
            if ( navigation.TryDismissCurrentBottomSheet()) return true;

            viewModel.Navigate("StudentHome");
        }

        return true;
    }
}
