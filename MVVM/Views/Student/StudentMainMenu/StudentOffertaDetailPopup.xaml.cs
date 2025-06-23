using CommunityToolkit.Maui.Views;
using PUC.MVVM.ViewModels.StudentViewModels;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentOffertaDetailPopup : Popup
{
	public StudentOffertaDetailPopup(StudentMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

}