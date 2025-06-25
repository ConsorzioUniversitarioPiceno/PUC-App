using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class CorsoDiLaureaM : ObservableObject
    {
        [ObservableProperty]
        [JsonProperty("id")]
        private int _idCorso;

        [ObservableProperty]
        [JsonProperty("designazione_corso")]
        private string _nomeCorso;
    }
}
