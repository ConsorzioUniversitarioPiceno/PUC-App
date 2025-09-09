using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using PUC.CustomResult;
using System.Collections.ObjectModel;

namespace PUC.MVVM.Models
{
    public partial class SellerM : ObservableObject
    {
        [ObservableProperty]
        private string _mainMenuPage;

        [ObservableProperty]
        [JsonProperty("pec")]
        private string _username;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        [JsonProperty("partitaIva")]
        private string _partitaIva;

        [ObservableProperty]
        [JsonProperty("ragione_sociale")]
        private string _ragioneSociale;

        [ObservableProperty]
        [JsonProperty("indirizzo")]
        private string _indirizzo;

        [ObservableProperty]
        [JsonProperty("provincia")]
        private string _provincia;

        [ObservableProperty]
        [JsonProperty("citta")]
        private string _città;

        [ObservableProperty]
        [JsonProperty("cap")]
        private string _cap;

        [ObservableProperty]
        [JsonProperty("promoter")]
        private string? _promoter;

        [ObservableProperty]
        [JsonProperty("referente")]
        private string? _referente;

        [ObservableProperty]
        [JsonProperty("editabile")]
        private bool _editabile;

        [ObservableProperty]
        private RegolamentoM _regolamento;

        [ObservableProperty]
        private InformativaM _informativa;

        [ObservableProperty]
        private AttivitàM _selectedAttività;

        [ObservableProperty]
        private AttivitàM _newAttività;

        [ObservableProperty]
        private AttivitàM _previewAttività;

        [ObservableProperty]
        private ObservableCollection<AttivitàM> _attivitàList;

        [ObservableProperty]
        [JsonProperty("notifica")]
        private bool _notificaScadenza;

        [ObservableProperty]
        [JsonProperty("giorniScadenza")]
        private string _giorniScadenza;

        [ObservableProperty]
        private ObservableCollection<string>? _promoterList;

    }
}
