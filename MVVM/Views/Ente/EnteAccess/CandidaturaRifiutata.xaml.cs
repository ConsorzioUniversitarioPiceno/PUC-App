using CommunityToolkit.Maui.Views;
using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteAccess;

public partial class CandidaturaRifiutata : Popup
{
	public CandidaturaRifiutata(EnteSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}