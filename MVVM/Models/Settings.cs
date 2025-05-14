using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class SettingsM : ObservableObject
    {
        [ObservableProperty]
        [JsonProperty("ES_NUM_DAY_PEC_CONFIRM")]
        private int _numDayPecConfirm;

        [ObservableProperty]
        [JsonProperty("DURATA_OFFERTE")]
        private int _defaultDurationOfferte;

        [ObservableProperty]
        [JsonProperty("MAX_DURATA_OFFERTA")]
        private int _maxDurationOfferte;

        [ObservableProperty]
        [JsonProperty("MAX_ANTICIPAZIONE_OFFERTA")]
        private int _maxAdvanceOfferte;
    }
}
