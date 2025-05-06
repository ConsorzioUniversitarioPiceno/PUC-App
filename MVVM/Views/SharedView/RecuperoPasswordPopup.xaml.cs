using CommunityToolkit.Maui.Views;
using PUC.MVVM.ViewModels.SharedViewModels;

namespace PUC.MVVM.Views.SharedView;

public partial class RecuperoPasswordPopup : Popup
{
	public RecuperoPasswordPopup(LoginVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}