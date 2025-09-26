using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace PUC.MVVM.Models
{
    public partial class AttivitàM : ObservableObject
    {
        [ObservableProperty]
        private bool _isSelected;

        [ObservableProperty]
        private bool _isHearted;

        [ObservableProperty]
        [JsonProperty("id")]
        private string _idInsegna;

        [ObservableProperty]
        [JsonProperty("nomeInsegna")]
        private string? _nomeInsegna;

        [ObservableProperty]
        [JsonProperty("indirizzo")]
        private string? _indirizzo;

        [ObservableProperty]
        [JsonProperty("provincia")]
        private string? _provincia;

        [ObservableProperty]
        [JsonProperty("citta")]
        private string? _città;

        [ObservableProperty]
        [JsonProperty("cap")]
        private string? _cap;

        [ObservableProperty]
        [JsonProperty("telefono")]
        private string? _telefono;

        [ObservableProperty]
        [JsonProperty("email")]
        private string? _email;

        [ObservableProperty]
        [JsonProperty("descrizione")]
        private string? _descrizione;

        [ObservableProperty]
        [JsonProperty("sitoWeb")]
        private string? _sitoWeb;

        [ObservableProperty]
        [JsonProperty("whatsapp")]
        private string? _whatsApp;

        [ObservableProperty]
        [JsonProperty("facebook")]
        private string? _facebook;

        [ObservableProperty]
        [JsonProperty("instagram")]
        private string? _instagram;

        [ObservableProperty]
        [JsonProperty("rating")]
        private string? _rating;

        [ObservableProperty]
        [JsonProperty("preferito")]
        private bool _preferito;

        [ObservableProperty]
        [JsonProperty("latitudine")]
        private double? _latitudine;

        [ObservableProperty]
        [JsonProperty("longitudine")]
        private double? _longitudine;

        [ObservableProperty]
        [JsonProperty("categoria")]
        private CategorieM? _selectedCategoria;

        [ObservableProperty]
        private ObservableCollection<CategorieM>? _categorie;

        [ObservableProperty]
        [JsonProperty("immagine")]
        private string? _immagineBase64;

        [ObservableProperty]
        private MediaM? _logo;

        [ObservableProperty]
        private ObservableCollection<MediaM>? _fotoList;

        [ObservableProperty]
        private NotificaM? _selectedNotifica;

        [ObservableProperty]
        private NotificaM? _newNotifica;

        [ObservableProperty]
        private ObservableCollection<NotificaM>? _notificheList;


        [ObservableProperty]
        private OffertaM _selectedOfferta;

        [ObservableProperty]
        private OffertaM _newOfferta;

        [ObservableProperty]
        private ObservableCollection<OffertaM> _offerteList;

        //With Scadenza
        [ObservableProperty]
        private ObservableCollection<OffertaM> _offerteWSList;

        //WithOut Scadenza
        [ObservableProperty]
        private ObservableCollection<OffertaM> _offerteWoSList;

        [ObservableProperty]
        private StatisticsM _statistics;

        [ObservableProperty]
        private bool _isAlreadyLoaded;

        [ObservableProperty]
        private bool _isWebSiteIconVisible;
        [ObservableProperty]
        private bool _isPhoneIconVisible;
        [ObservableProperty]
        private bool _isWhatsappIconVisible;
        [ObservableProperty]
        private bool _isInstagramIconVisible;
        [ObservableProperty]
        private bool _isFacebookIconVisible;

    }

}
