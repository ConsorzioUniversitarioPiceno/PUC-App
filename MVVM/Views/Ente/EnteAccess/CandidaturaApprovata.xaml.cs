using CommunityToolkit.Maui.Views;
using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteAccess;

public partial class CandidaturaApprovata : Popup
{
	public CandidaturaApprovata(EnteSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}