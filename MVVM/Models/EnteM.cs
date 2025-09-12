using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using PUC.CustomResult;
using System.Collections.ObjectModel;

namespace PUC.MVVM.Models
{
    public partial class EnteM : ObservableObject
    {
        [ObservableProperty]
        private string _mainMenuPage;

        [ObservableProperty]
        private string _idEnte;

        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string? _statoCandidatura;

        [ObservableProperty]
        [JsonProperty("codiceFiscale")]
        private string? _codiceFiscale;

        [ObservableProperty]
        [JsonProperty("nome")]
        private string? _nome;

        [ObservableProperty]
        [JsonProperty("indirizzo")]
        private string? _indirizzo;

        [ObservableProperty]
        [JsonProperty("numeroTelefono")]
        private string? _telefono;

        [ObservableProperty]
        [JsonProperty("email")]
        private string? _emailReferente;

        [ObservableProperty]
        private string? _provincia;

        [ObservableProperty]
        private string? _città;

        [ObservableProperty]
        private string? _descrizione;

        [ObservableProperty]
        private string? _sitoWeb;

        [ObservableProperty]
        private string? _whatsApp;

        [ObservableProperty]
        private string? _facebook;

        [ObservableProperty]
        private string? _instagram;

        [ObservableProperty]
        private string? _tikTok;

        [ObservableProperty]
        private string? _pathLogo;

        [ObservableProperty]
        private int? _rating;

        [ObservableProperty]
        private RegolamentoM _regolamento;

        [ObservableProperty]
        private InformativaM _informativa;

        [ObservableProperty]
        private ObservableCollection<string>? _pathFoto;

        [ObservableProperty]
        private EventoM? _selectedEvento;

        [ObservableProperty]
        private EventoM? _newEvento;

        [ObservableProperty]
        private ObservableCollection<EventoM>? _eventiList;

        [ObservableProperty]
        private NotificaM? _selectedNotifica;

        [ObservableProperty]
        private NotificaM? _newNotifica;

        [ObservableProperty]
        private ObservableCollection<NotificaM>? _notificheList;

        [ObservableProperty]
        private ObservableCollection<StatisticaM>? _statisticheList;

    }
}
