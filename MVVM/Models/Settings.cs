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
        public static double NumDayPecConfirm { get; set; }
        public static double DefaultDurationOfferte { get; set; }
        public static double MaxDurationOfferte { get; set; }
        public static double MaxAdvanceOfferte { get; set; }
        public static int PageSizeAttivitàList { get; set; }
        public static int PageSizeOfferteList { get; set; }
        public static int PageSizeNotificheList { get; set; }
        public static int PageSizeEventiList { get; set; }
        public static int QRCodeTimer { get; set; }
        public static int OtpTimer { get; set; }
        public static int MaxOtpRequest { get; set; }
        public static string CupContatti { get; set; }
        public static double AggiornamentoSogliaMetri { get; set; }
        public static double DefaultRadius { get; set; }
        public static int MaxIntervalloGiorni { get; set; }
        public static string DichiarazioneAccessibilità { get; set; }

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
                                case "MAX_INTERVALLO_GIORNI":
                                    MaxIntervalloGiorni = string.IsNullOrEmpty(s) ? 90 : int.Parse(s);
                                    break;
                                case "DICHIARAZIONE_DI_ACCESSIBILITA":
                                    DichiarazioneAccessibilità = string.IsNullOrEmpty(s) ? string.Empty : s;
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
    }
}
