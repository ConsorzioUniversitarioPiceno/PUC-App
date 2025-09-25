using PUC.MVVM.Models;
using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerStatistichePage : ContentView
{
    bool isAdjusting;

    public SellerStatistichePage()
    {
        InitializeComponent();
        this.Loaded += SellerStatistichePage_Loaded;
    }

    private async void SellerStatistichePage_Loaded(object sender, EventArgs e)
    {
        if (BindingContext is SellerMainMenuVM vm)
        {
            try
            {
                isAdjusting = true;

                vm.Seller.SelectedAttività.Statistics.DataInizio = DateTime.Today.AddDays(-30);
                vm.Seller.SelectedAttività.Statistics.DataFine = DateTime.Today.AddDays(-1);

                StartDatePicker.Date = vm.Seller.SelectedAttività.Statistics.DataInizio;
                EndDatePicker.Date = vm.Seller.SelectedAttività.Statistics.DataFine;
            }
            finally
            {
                isAdjusting = false;
            }

            await vm.LoadStats_();
        }
    }

    private void OpenStartDatePicker(object sender, TappedEventArgs e)
    {
        StartDatePicker.Focus();
    }
    private void OpenEndDatePicker(object sender, TappedEventArgs e)
    {
        EndDatePicker.Focus();
    }

    private void StartDatePicker_DateSelected(object sender, DateChangedEventArgs e)
    {
        if (isAdjusting) return;
        try
        {
            isAdjusting = true;

            var today = DateTime.Today;

            // Data inizio scelta
            var start = e.NewDate.Date;
            if (start > today) start = today;

            // Data fine corrente (clampata a oggi)
            var endCandidate = EndDatePicker.Date.Date;
            if (endCandidate > today) endCandidate = today;

            DateTime end;

            if (start > endCandidate)
            {
                // se la nuova start è dopo la fine → end = start + 1 mese
                end = start.AddMonths(1);
            }
            else
            {
                // altrimenti end rimane il candidate
                end = endCandidate;
            }

            // Limite max giorni (90) → opzionale, utile se un giorno abbassi da 30 a meno
            var maxEnd = start.AddDays(SettingsM.MaxIntervalloGiorni);
            if (end > maxEnd) end = maxEnd;

            // Clamp finale a oggi
            if (end > today) end = today;

            // Applica
            StartDatePicker.Date = start;
            EndDatePicker.Date = end;
        }
        finally { isAdjusting = false; }
    }

    private void EndDatePicker_DateSelected(object sender, DateChangedEventArgs e)
    {

        if (isAdjusting) return;
        try
        {
            isAdjusting = true;

            var today = DateTime.Today;

            // End: tieni la scelta, ma non oltre oggi
            var end = e.NewDate.Date;
            if (end > today) end = today;

            // Start corrente
            var start = StartDatePicker.Date.Date;

            // Se End è antecedente a Start -> sposta Start a 1 mese prima di End
            if (end < start)
                start = end.AddMonths(-1);

            // (opzionale) Limite giorni: Start non più lontana di X giorni prima di End
            var minStartByDays = end.AddDays(-SettingsM.MaxIntervalloGiorni);
            if (start < minStartByDays)
                start = minStartByDays;

            // Di sicurezza: Start non oltre End
            if (start > end)
                start = end;

            // Applica
            StartDatePicker.Date = start;
            EndDatePicker.Date = end;
        }
        finally { isAdjusting = false; }

    }
}