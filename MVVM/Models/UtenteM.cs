using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class UtenteM : ObservableObject
    {
        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        public string _password;

        [ObservableProperty]
        [JsonProperty("tipo")]
        public string _tipoAccount;

        [ObservableProperty]
        public string _tokenFMC;

        [ObservableProperty]
        [JsonProperty("access")]
        public string _authToken;

        [ObservableProperty]
        [JsonProperty("refresh")]
        public string _refreshToken;
    }
}
