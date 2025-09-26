using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentHomePage : ContentView
{
    public StudentHomePage(StudentMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnRemainingItemsThresholdReached(object sender, EventArgs e)
    {
        if (BindingContext is StudentMainMenuVM viewModel)
        {
            await viewModel.LoadAttivitàStud_();
        }
    }

    private void Entry_TextChanged(object sender, TextChangedEventArgs e)
    {

        if (BindingContext is StudentMainMenuVM viewModel)
        {
            if (xMark != null)
            {
                bool visible = e.NewTextValue?.Length > 0;
                xMark.IsVisible = visible;
            }

            int length = e.NewTextValue?.Length ?? 0;

            if (length == 0 || length >= 4)
            {
                viewModel.CanSearch = true;
                viewModel.CercaButtonColor = "#E65C00"; 
            }
            else
            {
                viewModel.CanSearch = false;
                viewModel.CercaButtonColor = "#A9A9A9"; 
            }

        }
    }

    private void CategorieCV_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var item = e.CurrentSelection?.FirstOrDefault();
        if (item is not null)
        {
            // Scorri fino all'elemento selezionato
            CategorieCV.ScrollTo(item, position: ScrollToPosition.Center, animate: true);
        }
    }
}