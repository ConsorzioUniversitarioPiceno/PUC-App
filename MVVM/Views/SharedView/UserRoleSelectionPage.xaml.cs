using PUC.MVVM.ViewModels.SharedViewModels;

namespace PUC.MVVM.Views.SharedView;

public partial class UserRoleSelectionPage : ContentPage
{
	public UserRoleSelectionPage(LoginVM viewModel)
	{
		InitializeComponent(); 
		BindingContext = viewModel;
    }

}