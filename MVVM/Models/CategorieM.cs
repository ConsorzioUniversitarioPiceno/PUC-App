using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

namespace PUC.MVVM.Models
{
    public partial class CategorieM : ObservableObject
    {
        [ObservableProperty]
        [JsonProperty("id")]
        private int _idCategoria;

        [ObservableProperty]
        [JsonProperty("idPreferenza")]
        private string? _idPreferenza;

        [ObservableProperty]
        [JsonProperty("nome_categoria")]
        private string? _nomeCategoria;

        [ObservableProperty]
        [JsonProperty("posizione")]
        private int? _position;

        [ObservableProperty]
        [JsonProperty("preferito")]
        private bool? _isLiked;

        [ObservableProperty]
        private bool? _isVisible;
    }
}
