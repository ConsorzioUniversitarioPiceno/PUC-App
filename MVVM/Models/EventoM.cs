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
        [JsonProperty("organizzatore")]
        private EnteM? _organizzatore;

        [ObservableProperty]
        [JsonProperty("prenotata")]
        private bool _isBooked;

        [ObservableProperty]
        [JsonProperty("titolo")]
        private string? _titolo;

        [ObservableProperty]
        [JsonProperty("descrizione")]
        private string? _descrizione;

        [ObservableProperty]
        private bool _isSingleDay;

        [ObservableProperty]
        private bool _isMultiDay;

        [ObservableProperty]
        [JsonProperty("dataInizio")]
        private DateTime _data;

        [ObservableProperty]
        [JsonProperty("orarioInizio")]
        private TimeSpan? _orario;

        [ObservableProperty]
        [JsonProperty("dataFine")]
        private DateTime? _dataFine;

        [ObservableProperty]
        private EventDayM _dataEvento;

        [ObservableProperty]
        private ObservableCollection<EventDayM> _dateEventoList;

        [ObservableProperty]
        private string? _dateEventoTxt;

        [ObservableProperty]
        private DateTime? _dataPrenotazione;

        [ObservableProperty]
        [JsonProperty("prenotazioni")]
        private ObservableCollection<DateTime> _prenotazioni;

        [ObservableProperty]
        private DateTime _newChiusura;

        [ObservableProperty]
        [JsonProperty("chiusure")]
        private ObservableCollection<DateTime> _chiusure;

        [ObservableProperty]
        private bool _isNewChiusuraAddDateEnabled;

        [ObservableProperty]
        private bool _isNewChiusuraModDateEnabled;

        [ObservableProperty]
        [JsonProperty("luogo")]
        private string? _location;

        [ObservableProperty]
        [JsonProperty("latitudine")]
        private double? _latitudine;

        [ObservableProperty]
        [JsonProperty("longitudine")]
        private double? _longitudine;

        [ObservableProperty]
        [JsonProperty("immagineBase64")]
        private string? _immagineBase64;

        [ObservableProperty]
        private MediaM? _foto;

        [ObservableProperty]
        private bool _hasLimitedSeats;

        [ObservableProperty]
        [JsonProperty("numeroPosti")]
        private string? _totalSeats;

        [ObservableProperty]
        [JsonProperty("occupati")]
        private string? _bookedSeats;

        [ObservableProperty]
        private string _seatsStatus;

        [ObservableProperty]
        private string _seatsStatusColor;

        [ObservableProperty]
        private string? _availableSeats;

        [ObservableProperty]
        [JsonProperty("omaggio")]
        private bool _isOmaggio;

        [ObservableProperty]
        [JsonProperty("paid")]
        private bool _isPaid;

        [ObservableProperty]
        [JsonProperty("costoEvento")]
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
        [JsonProperty("inviaNotifica")]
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

    public partial class EventDayM : ObservableObject
    {
        [ObservableProperty]
        private DateTime _dataGiornata;

        [ObservableProperty]
        private bool _canBook;

        [ObservableProperty]
        private bool _isBooked;

        [ObservableProperty]
        private bool _isSoldOut;

        [ObservableProperty]
        private bool _isClosed;
    }
}
