using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace PUC.MVVM.Models
{
    public partial class RegolamentoM : ObservableObject
    {

        [ObservableProperty]
        [JsonProperty("chiave")]
        private string _chiave;

        [ObservableProperty]
        [JsonProperty("valore")]
        private string _valore;
    }
}
