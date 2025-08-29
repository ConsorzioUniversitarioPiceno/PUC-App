using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class FeedbackM : ObservableObject
    {
        [ObservableProperty]
        [JsonProperty("idTransazione")]
        private string? _id;

        [ObservableProperty]
        [JsonProperty("valutazione")]
        private string? _valutazione;

        [ObservableProperty]
        [JsonProperty("nome")]
        private string? _nome;

        [ObservableProperty]
        [JsonProperty("dataTransazione")]
        private DateTime _data;

    }
}
