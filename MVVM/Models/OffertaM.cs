using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace PUC.MVVM.Models
{
    public partial class OffertaM : ObservableObject
    {
        [ObservableProperty]
        [JsonProperty("id")]
        private string? _idOfferta;

        [ObservableProperty]
        [JsonProperty("titolo")]
        private string? _titolo;

        [ObservableProperty]
        [JsonProperty("descrizione")]
        private string? _descrizione;

        [ObservableProperty]
        private string? _offertaColor;

        [ObservableProperty]
        private bool _hasNoExpiration;

        [ObservableProperty]
        private bool _canExpire;

        [ObservableProperty]
        [JsonProperty("dataInizio")]
        private DateTime? _dataInizio;

        [ObservableProperty]
        [JsonProperty("dataScadenza")]
        private DateTime? _dataFine;

        [ObservableProperty]
        [JsonProperty("omaggio")]
        private bool _isOmaggio;

        [ObservableProperty]
        private bool _isPercentage;

        [ObservableProperty]
        private bool _isEuro;

        [ObservableProperty]
        [JsonProperty("scontoX100")]
        private string? _scontoPercentuale;

        [ObservableProperty]
        [JsonProperty("scontoValore")]
        private string? _scontoEuro;

        [ObservableProperty]
        [JsonProperty("notifica")]
        private bool _sendNotifica;
        public string? DescrizioneSintetica
        {
            get
            {
                if (IsOmaggio)
                    return "Omaggio";
                else if (!string.IsNullOrEmpty(ScontoEuro))
                    return $"Sconto di €{ScontoEuro}";
                else if (!string.IsNullOrEmpty(ScontoPercentuale))
                    return $"Sconto del {ScontoPercentuale}%";
                else
                    return string.Empty;
            }
        }

        [ObservableProperty]
        private string _popupOffertaDurata;

        [ObservableProperty]
        private string _popupOffertaTipo;

        [ObservableProperty]
        private int _offertaWSHeight = 110;

        [ObservableProperty]
        private bool _isOffertaWSExtended;

        [ObservableProperty]
        private int _offertaWoSHeight = 100;

        [ObservableProperty]
        private bool _isOffertaWoSExtended;
    }


}
