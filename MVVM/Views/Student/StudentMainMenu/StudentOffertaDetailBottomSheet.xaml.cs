using PUC.MVVM.ViewModels.StudentViewModels;
using The49.Maui.BottomSheet;

namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentOffertaDetailBottomSheet : BottomSheet
{
	public StudentOffertaDetailBottomSheet(StudentMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}