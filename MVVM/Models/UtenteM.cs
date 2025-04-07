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
        public string _tipoAccount;

        [ObservableProperty]
        public string _tokenFMC;

        [ObservableProperty]
        [JsonProperty("authtoken")]
        public string _authToken;

        [ObservableProperty]
        [JsonProperty("refreshtoken")]
        public string _refreshToken;
    }
}
