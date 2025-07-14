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
        private DateTime DataOraInvio
        {
            set
            {
                DataInvio = DateOnly.FromDateTime(value);
                OraInvio = TimeOnly.FromDateTime(value);
            }
        }

        [JsonIgnore]
        public DateTime DataInvioBindable
        {
            get => DataInvio.ToDateTime(TimeOnly.MinValue);
            set => DataInvio = DateOnly.FromDateTime(value);
        }

        [JsonIgnore]
        public TimeSpan OraInvioBindable
        {
            get => OraInvio.ToTimeSpan();
            set => OraInvio = TimeOnly.FromTimeSpan(value);
        }

        [ObservableProperty]
        private DateOnly _dataInvio;

        partial void OnDataInvioChanged(DateOnly value)
        {
            OnPropertyChanged(nameof(DataInvioBindable));
        }

        [ObservableProperty]
        private TimeOnly _oraInvio;

        partial void OnOraInvioChanged(TimeOnly value)
        {
            OnPropertyChanged(nameof(OraInvioBindable));
        }
    }

}
