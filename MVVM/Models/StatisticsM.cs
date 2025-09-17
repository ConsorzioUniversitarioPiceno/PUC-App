using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace PUC.MVVM.Models
{
    public partial class StatisticsM : ObservableObject
    {
        [ObservableProperty]
        private DateTime _dataInizio;

        [ObservableProperty]
        private DateTime _dataFine;

        [ObservableProperty]
        [JsonProperty("media")]
        private string? _mediaFeedBack;

        [ObservableProperty]
        [JsonProperty("divisore")]
        private string? _numeroFeedBack;

        [ObservableProperty]
        [JsonProperty("transazioni")]
        private string? _numeroTransazioni;

        [ObservableProperty]
        [JsonProperty("transazioniTot")]
        private string? _numeroTransazioniTot;

        [ObservableProperty]
        private double? _percentualeTransazioni;
    }
}

