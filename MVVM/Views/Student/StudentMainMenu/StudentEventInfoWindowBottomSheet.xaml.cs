using PUC.MVVM.ViewModels.StudentViewModels;
using The49.Maui.BottomSheet;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentEventInfoWindowBottomSheet : BottomSheet
{
	public StudentEventInfoWindowBottomSheet(StudentMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}