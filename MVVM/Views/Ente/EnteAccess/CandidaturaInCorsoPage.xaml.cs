using CommunityToolkit.Maui.Views;
using PUC.MVVM.ViewModels.EnteViewModels;

namespace PUC.MVVM.Views.Ente.EnteAccess;

public partial class CandidaturaInCorsoPage : Popup
{
	public CandidaturaInCorsoPage(EnteSignUpVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}