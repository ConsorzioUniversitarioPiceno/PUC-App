using CommunityToolkit.Mvvm.ComponentModel;

namespace PUC.MVVM.Models
{
    public partial class OffertaM : ObservableObject
    {
        [ObservableProperty]
        private string _idOfferta;

        [ObservableProperty]
        private string _titolo;

        [ObservableProperty]
        private string _descrizione;

        [ObservableProperty]
        private bool _hasNoExpiration;

        [ObservableProperty]
        private bool _canExpire;

        [ObservableProperty]
        private DateTime? _dataInizio;

        [ObservableProperty]
        private DateTime? _dataFine;

        [ObservableProperty]
        private bool _isOmaggio;

        [ObservableProperty]
        private bool _isPercentage;

        [ObservableProperty]
        private string? _scontoPercentuale;

        [ObservableProperty]
        private bool _isEuro;

        [ObservableProperty]
        private string? _scontoEuro;

        [ObservableProperty]
        private bool _sendNotifica;

    }

    public enum TipoOfferta
    {
        Nessuno,
        Omaggio,
        ScontoPercentuale,
        ScontoEuro
    }

}
