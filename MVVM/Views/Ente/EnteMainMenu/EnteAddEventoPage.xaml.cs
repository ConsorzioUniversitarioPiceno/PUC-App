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

public partial class EnteAddEventoPage : ContentPage
{
    public EnteAddEventoPage(EnteMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnteMainMenuVM viewModel)
        {
            viewModel.InitilizeAddEvento();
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

    private void OnDataInizioDateSelected(object sender, DateChangedEventArgs e)
    {
        if (BindingContext is EnteMainMenuVM vm && vm.Ente?.NewEvento != null && vm.Ente.NewEvento.IsMultiDay)
        {
            var dataInizio = e.NewDate.Date;
            var dataFine = vm.Ente.NewEvento.DataFine;
            if (vm.Ente.NewEvento.Chiusure != null && dataFine != null)
            {
                var toRemove = vm.Ente.NewEvento.Chiusure
                    .Where(d => d < dataInizio || d > dataFine || d == dataInizio || d == dataFine)
                    .ToList();
                foreach (var d in toRemove)
                    vm.Ente.NewEvento.Chiusure.Remove(d);
            }
        }
    }

    private void OnDataFineDateSelected(object sender, DateChangedEventArgs e)
    {
        if (BindingContext is EnteMainMenuVM vm && vm.Ente?.NewEvento != null && vm.Ente.NewEvento.IsMultiDay)
        {
            var dataInizio = vm.Ente.NewEvento.Data;
            var dataFine = e.NewDate.Date;
            if (vm.Ente.NewEvento.Chiusure != null)
            {
                var toRemove = vm.Ente.NewEvento.Chiusure
                    .Where(d => d < dataInizio || d > dataFine || d == dataInizio || d == dataFine)
                    .ToList();
                foreach (var d in toRemove)
                    vm.Ente.NewEvento.Chiusure.Remove(d);
            }
        }
    }

    private async void AddChiusuraLabelTapped(object sender, EventArgs e)
    {
        if (BindingContext is not EnteMainMenuVM vm) return;

        vm.Ente.NewEvento.NewChiusura = DateTime.Today;
        vm.Ente.NewEvento.IsNewChiusuraAddDateEnabled = true;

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
        if (BindingContext is EnteMainMenuVM vm)
        {
            if (vm.Ente.NewEvento.IsNewChiusuraAddDateEnabled && vm.Ente.NewEvento.IsMultiDay)
            {
                vm.Ente.NewEvento.IsNewChiusuraAddDateEnabled = false;

                await vm.AddChiusura_("Add");

            }
        }
    }

}
