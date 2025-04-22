using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class MediaM : ObservableObject
    {

        [ObservableProperty]
        [JsonProperty("base64")]
        private string? _base64String;

        [ObservableProperty]
        [JsonProperty("isLogo")]
        private bool _isLogo;

        [ObservableProperty]
        [JsonProperty("nome")]
        private string? _fileName;

        [ObservableProperty]
        public ImageSource _imageFile;

    }

    //[ObservableProperty]
    //public FileResult _mediaFile;

    //[ObservableProperty]
    //private string? _mediaPath;

}
