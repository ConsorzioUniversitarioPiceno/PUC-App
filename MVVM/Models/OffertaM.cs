using CommunityToolkit.Mvvm.ComponentModel;

namespace PUC.MVVM.Models
{
    public partial class OffertaM : ObservableObject
    {

        [ObservableProperty]
        private string? _titolo;

        [ObservableProperty]
        private string? _descrizioneM;

        [ObservableProperty]
        private bool? _hasExpiration;

        [ObservableProperty]
        private DateTime _dataInizio;

        [ObservableProperty]
        private DateTime _dataFine;

        [ObservableProperty]
        private bool? _isExpired;

        [ObservableProperty]
        private TipoOfferta _tipo;

        [ObservableProperty]
        private decimal? _percentualeSconto;

        [ObservableProperty]
        private decimal? _scontoEuro;

        //public bool InviaNotifica { get; set; }

    }

    public enum TipoOfferta
    {
        Nessuno,
        Omaggio,
        ScontoPercentuale,
        ScontoEuro
    }

}
