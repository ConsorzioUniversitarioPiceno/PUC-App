using PUC.MVVM.ViewModels.EnteViewModels;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
#if ANDROID
using Android.Widget;
#endif
#if IOS
using UIKit;
#endif

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteEventoDetailPage : ContentPage
{
    public EnteEventoDetailPage(EnteMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.InitializeModEvento();
        }
    }
    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.GoBack_ToMainMenu_("EnteEventi");
        }

        return true;
    }
    // Handler per il DatePicker DataInizio
    private void OnDataInizioDateSelected(object sender, DateChangedEventArgs e)
    {
        if (BindingContext is EnteMainMenuVM vm && vm.Ente?.SelectedEvento != null && vm.Ente.SelectedEvento.IsMultiDay)
        {
            var dataInizio = e.NewDate.Date;
            var dataFine = vm.Ente.SelectedEvento.DataFine;
            if (vm.Ente.SelectedEvento.Chiusure != null && dataFine != null)
            {
                var toRemove = vm.Ente.SelectedEvento.Chiusure
                    .Where(d => d < dataInizio || d > dataFine || d == dataInizio || d == dataFine)
                    .ToList();
                foreach (var d in toRemove)
                    vm.Ente.SelectedEvento.Chiusure.Remove(d);
            }
        }
    }

    // Handler per il DatePicker DataFine
    private void OnDataFineDateSelected(object sender, DateChangedEventArgs e)
    {
        if (BindingContext is EnteMainMenuVM vm && vm.Ente?.SelectedEvento != null && vm.Ente.SelectedEvento.IsMultiDay)
        {
            var dataInizio = vm.Ente.SelectedEvento.Data;
            var dataFine = e.NewDate.Date;
            if (vm.Ente.SelectedEvento.Chiusure != null)
            {
                var toRemove = vm.Ente.SelectedEvento.Chiusure
                    .Where(d => d < dataInizio || d > dataFine || d == dataInizio || d == dataFine)
                    .ToList();
                foreach (var d in toRemove)
                    vm.Ente.SelectedEvento.Chiusure.Remove(d);
            }
        }
    }
    private async void AddChiusuraLabelTapped(object sender, EventArgs e)
    {
        if (BindingContext is not EnteMainMenuVM vm) return;

        vm.Ente.SelectedEvento.NewChiusura = DateTime.Today;
        vm.Ente.SelectedEvento.IsNewChiusuraModDateEnabled = true;

#if ANDROID
        var native = AddChiusuraDatePicker?.Handler?.PlatformView as EditText;
        native?.PerformClick(); 
#elif IOS
        var native = AddChiusuraDatePicker?.Handler?.PlatformView as UITextField;
        native?.BecomeFirstResponder();
#else
        AddChiusuraDatePicker?.Focus();
#endif
    }

    private async void OnNewChiusuraAddDateSelected(object sender, DateChangedEventArgs e)
    {
        if (BindingContext is EnteMainMenuVM vm )
        {
            if (vm.Ente.SelectedEvento.IsNewChiusuraModDateEnabled && vm.Ente.SelectedEvento.IsMultiDay)
            {
                vm.Ente.SelectedEvento.IsNewChiusuraModDateEnabled = false;

                await vm.AddChiusura_("Modify");
            }
        }
    }

}
