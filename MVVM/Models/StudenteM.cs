using CommunityToolkit.Mvvm.ComponentModel;
using Maui.GoogleMaps;
using Newtonsoft.Json;
using PUC.CustomResult;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class StudenteM : ObservableObject
    {
        [ObservableProperty]
        private string _mainMenuPage;

        [ObservableProperty]
        [JsonProperty("id")]
        private string _idStudente;

        [ObservableProperty]
        [JsonProperty("token")]
        private string? _tokenJWT;

        [ObservableProperty]
        private ImageSource? _qrCodeImage;

        [ObservableProperty]
        [JsonProperty("nome")]
        private string? _nome;

        [ObservableProperty]
        [JsonProperty("cognome")]
        private string? _cognome;

        [ObservableProperty]
        [JsonProperty("email")]
        private string? _email;

        [ObservableProperty]
        private string? _password;

        [ObservableProperty]
        private int? _eta;

        [ObservableProperty]
        [JsonProperty("dataDiNascita")]
        private DateOnly? _dataDiNascita;

        [ObservableProperty]
        [JsonProperty("indirizzo")]
        private string? _indirizzo;

        [ObservableProperty]
        [JsonProperty("citta")]
        private string? _citta;

        [ObservableProperty]
        [JsonProperty("nazione")]
        private string? _nazione;

        [ObservableProperty]
        [JsonProperty("telefono")]
        private string? _telefono;

        [ObservableProperty]
        private string? _pathQRCode;

        [ObservableProperty]
        private RegolamentoM? _regolamento;

        [ObservableProperty]
        private InformativaM? _informativa;

        [ObservableProperty]
        [JsonProperty("privacy")]
        private bool _privacy;

        [ObservableProperty]
        [JsonProperty("universitaCorsi")]
        private CorsoDiLaureaM? _corsoDiLaurea;

        [ObservableProperty]
        private CorsoDiLaureaM? _corsoDiLaureaSelezionato;

        [ObservableProperty]
        [JsonProperty("altro")]
        private string? _altroCorsoDiLaurea;

        [ObservableProperty]
        private ObservableCollection<CorsoDiLaureaM>? _corsiDiLaureaList;

        [ObservableProperty]
        private ObservableCollection<UniversitàM>? _uniList;

        [ObservableProperty]
        [JsonProperty("universita")]
        private UniversitàM _selectedUni;

        [ObservableProperty]
        private ObservableCollection<CategorieM>? _categorieList;

        [ObservableProperty]
        private CategorieM _selectedCategoria;

        [ObservableProperty]
        [JsonProperty("studentiPreferenze")]
        private ObservableCollection<CategorieM>? _preferenzeList;

        [ObservableProperty]
        private CategorieM _selectedPreferenza;

        [ObservableProperty]
        private ObservableCollection<AttivitàM>? _attivitàList;

        [ObservableProperty]
        private AttivitàM _selectedAttività;

        [ObservableProperty]
        private AttivitàM _infoWindowAttività;

        [ObservableProperty]
        private bool _hasMoreItems;

        [ObservableProperty]
        private int _currentAttivitàPage = 0;

        [ObservableProperty]
        private ObservableCollection<AttivitàM>? _likedAttivitàList;

        [ObservableProperty]
        private ObservableCollection<NotificaM>? _notificheList;

        [ObservableProperty]
        private EventoM _selectedEvento;

        [ObservableProperty]
        private EventoM _infoWindowEvento;

        [ObservableProperty]
        private ObservableCollection<EventoM>? _eventsList;

        [ObservableProperty]
        private ObservableCollection<EventoM>? _bookedEvents;

        [ObservableProperty]
        private bool _hasMoreEventi;

        [ObservableProperty]
        private int _currentEventoPage = 0;

        [ObservableProperty]
        private ObservableCollection<Pin>? _pinsList;

        [ObservableProperty]
        private FeedbackM _feedback;

        [ObservableProperty]
        private ObservableCollection<FeedbackM>? _feedbackList;

        [ObservableProperty]
        private int _notificationNumber;

        [ObservableProperty]
        private bool _areFeedbacksChecked;

        [ObservableProperty]
        private bool _zeroFeedbackTrovati;

        [ObservableProperty]
        private bool _isNotificationCircleVisible;

        [ObservableProperty]
        private int _timeLeft;

        [ObservableProperty]
        private bool _isPrivacyAccepted;

        [ObservableProperty]
        private bool _zeroEventiTrovati;

        [ObservableProperty]
        private bool _yesRadioButton = false;

        [ObservableProperty]
        private bool _noRadioButton = false;

        [ObservableProperty]
        private string? _chiaveAttivitàOld;

        [ObservableProperty]
        private string? _chiaveEvento;

        [ObservableProperty]
        private string? _chiaveEventoOld;

        [ObservableProperty]
        private DateTime? _chiaveDataEvento;

        [ObservableProperty]
        private DateTime? _chiaveDataEventoOld;

        [ObservableProperty]
        [JsonProperty("latitudine")]
        private string? _latitudine;

        [ObservableProperty]
        [JsonProperty("longitudine")]
        private string? _longitudine;

        [ObservableProperty]
        private Position _posizione;

        [ObservableProperty]
        private CameraUpdate _posizioneCamera;

    }
}
