using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using PUC.CustomResult;
using PUC.MVVM.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Constants = PUC.MVVM.Utilities.Constants;

namespace PUC.MVVM.Models
{
    public static class SettingsM 
    {
        public static double NumDayPecConfirm { get; set; } = 0;
        public static double DefaultDurationOfferte { get; set; } = 0;
        public static double MaxDurationOfferte { get; set; } = 0;
        public static double MaxAdvanceOfferte { get; set; } = 0;
        public static int PageSizeAttivitàList { get; set; } = 0;
        public static int PageSizeOfferteList { get; set; } = 0;
        public static int PageSizeNotificheList { get; set; } = 0;
        public static int PageSizeEventiList { get; set; } = 0;
        public static int QRCodeTimer { get; set; } = 0;
        public static int OtpTimer { get; set; } = 0;
        public static int MaxOtpRequest { get; set; } = 0;
        public static string CupContatti { get; set; } = string.Empty;

        public static double AggiornamentoSogliaMetri;
        public static double DefaultRadius;

        public static float ZoomMin;
        public static float ZoomMax;

        public static async Task GetSettings()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/settings";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        // Deserializza direttamente l'array JSON
                        var settingsArray = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(objRisposta.Text);
                        
                        string? s = string.Empty;

                        foreach (var item in settingsArray)
                        {
                            s = item["valore"].ToString();
                            switch (item["chiave"].ToString())
                            {
                                case "ES_NUM_DAY_PEC_CONFIRM":
                                    NumDayPecConfirm = string.IsNullOrEmpty(s) ? 0 : double.Parse(s);
                                    break;
                                case "DURATA_OFFERTE":
                                    DefaultDurationOfferte = string.IsNullOrEmpty(s) ? 0 : double.Parse(s);
                                    break;
                                case "MAX_DURATA_OFFERTA":
                                    MaxDurationOfferte = string.IsNullOrEmpty(s) ? 0 : double.Parse(s);
                                    break;
                                case "MAX_ANTICIPAZIONE_OFFERTA":
                                    MaxAdvanceOfferte = string.IsNullOrEmpty(s) ? 0 : double.Parse(s);
                                    break;
                                case "PAGE_SIZE_ATTIVITÀLIST":
                                    PageSizeAttivitàList = string.IsNullOrEmpty(s) ? 10 : int.Parse(s);
                                    break;
                                case "PAGE_SIZE_OFFERTELIST":
                                    PageSizeOfferteList = string.IsNullOrEmpty(s) ? 10 : int.Parse(s);
                                    break;
                                case "PAGE_SIZE_NOTIFICHELIST":
                                    PageSizeNotificheList = string.IsNullOrEmpty(s) ? 10 : int.Parse(s);
                                    break;
                                case "PAGE_SIZE_EVENTILIST":
                                    PageSizeEventiList = string.IsNullOrEmpty(s) ? 10 : int.Parse(s);
                                    break;
                                case "QRCODE_TIMER":
                                    QRCodeTimer = string.IsNullOrEmpty(s) ? 300 : int.Parse(s);
                                    break;
                                case "OTP_TIMER":
                                    OtpTimer = string.IsNullOrEmpty(s) ? 180 : int.Parse(s);
                                    break;
                                case "MAX_OTP_REQUEST":
                                    MaxOtpRequest = string.IsNullOrEmpty(s) ? 3 : int.Parse(s);
                                    break;
                                case "CUP_CONTATTI":
                                    CupContatti = string.IsNullOrEmpty(s) ? string.Empty : s;
                                    break;
                                case "AGGIORNAMENTO_SOGLIA_METRI":
                                    AggiornamentoSogliaMetri = string.IsNullOrEmpty(s) ? 500 : int.Parse(s);
                                    break;
                                case "DEFAULT_RADIUS":
                                    DefaultRadius = string.IsNullOrEmpty(s) ? 1000 : int.Parse(s);
                                    break;
                                case "ZOOM_MIN":
                                    ZoomMin = string.IsNullOrEmpty(s) ? 14f : float.Parse(s, CultureInfo.InvariantCulture);
                                    break;
                                case "ZOOM_MAX":
                                    ZoomMax = string.IsNullOrEmpty(s) ? 18f : float.Parse(s, CultureInfo.InvariantCulture);
                                    break;

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetSettings", "1.0", ex.Message);
            }
        }

        //[ObservableProperty]
        //[JsonProperty("ES_NUM_DAY_PEC_CONFIRM")]
        //private int _numDayPecConfirm;

        //[ObservableProperty]
        //[JsonProperty("DURATA_OFFERTE")]
        //private int _defaultDurationOfferte;

        //[ObservableProperty]
        //[JsonProperty("MAX_DURATA_OFFERTA")]
        //private int _maxDurationOfferte;

        //[ObservableProperty]
        //[JsonProperty("MAX_ANTICIPAZIONE_OFFERTA")]
        //private int _maxAdvanceOfferte;
    }

    //public static class SettingsM 
    //{
    //    [ObservableProperty]
    //    [JsonProperty("ES_NUM_DAY_PEC_CONFIRM")]
    //    private int _numDayPecConfirm;

    //    [ObservableProperty]
    //    [JsonProperty("DURATA_OFFERTE")]
    //    private int _defaultDurationOfferte;

    //    [ObservableProperty]
    //    [JsonProperty("MAX_DURATA_OFFERTA")]
    //    private int _maxDurationOfferte;

    //    [ObservableProperty]
    //    [JsonProperty("MAX_ANTICIPAZIONE_OFFERTA")]
    //    private int _maxAdvanceOfferte;
    //}
}
