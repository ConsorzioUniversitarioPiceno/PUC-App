using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace PUC.MVVM.Models
{
    public partial class EventoM : ObservableObject
    {
        [ObservableProperty]
        [JsonProperty("id")]
        private string? _idEvento;

        [ObservableProperty]
        [JsonProperty("titolo")]
        private string? _titolo;

        [ObservableProperty]
        [JsonProperty("descrizione")]
        private string? _descrizione;

        [ObservableProperty]
        private DateTime _data;

        [ObservableProperty]
        private TimeSpan _orario;

        [ObservableProperty]
        private string? _location;

        [ObservableProperty]
        private ObservableCollection<MediaM>? _fotoList;

        [ObservableProperty]
        private bool? _hasLimitedSeats;

        [ObservableProperty]
        private int _totalSeats;

        [ObservableProperty]
        private int _bookedSeats;

        [ObservableProperty]
        private int _availableSeats;

        [ObservableProperty]
        [JsonProperty("omaggio")]
        private bool _isOmaggio;

        [ObservableProperty]
        [JsonProperty("paid")]
        private bool _isPaid;

        [ObservableProperty]
        [JsonProperty("prezzo")]
        private string? _prezzoEvento;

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

    }

}
