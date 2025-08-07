using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace PUC.MVVM.Models
{
    public partial class NotificaM : ObservableObject
    {
        [ObservableProperty]
        [JsonProperty("id")]
        private int _idNotifica;

        [ObservableProperty]
        [JsonProperty("titolo")]
        private string? _titolo;

        [ObservableProperty]
        [JsonProperty("testo")]
        private string? _descrizione;

        [JsonProperty("dataOraInvio")]
        public string? DataOraInvioRaw { get; set; }

        [ObservableProperty]
        private DateTime _dataInvio;

        [ObservableProperty]
        private TimeSpan _oraInvio;
    }

}
