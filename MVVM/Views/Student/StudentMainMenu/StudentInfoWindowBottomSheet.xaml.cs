using PUC.MVVM.ViewModels.StudentViewModels;
using The49.Maui.BottomSheet;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentInfoWindowBottomSheet : BottomSheet
{
	public StudentInfoWindowBottomSheet(StudentMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
} 