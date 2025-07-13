using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentEventDetailPage : ContentPage
{
	public StudentEventDetailPage(StudentMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    //protected async override void OnAppearing()
    //{
    //    base.OnAppearing();

    //    if (BindingContext is StudentMainMenuVM viewModel)
    //    {
    //        await viewModel.InitEventDetailPage();
    //    }
    //}

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is StudentMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("StudentHome");
        }

        return true;
    }
}