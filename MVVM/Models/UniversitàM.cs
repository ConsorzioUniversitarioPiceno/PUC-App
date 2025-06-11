using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace PUC.MVVM.Models
{
    public partial class UniversitàM : ObservableObject
    {

        [ObservableProperty]
        [JsonProperty("id")]
        private string _idUniversità;

        [ObservableProperty]
        [JsonProperty("dominio_mail_studenti")]
        private string _dominioUniversità;

        [ObservableProperty]
        [JsonProperty("nome_ateneo")]
        private string _nomeAteneo;

    }
}
