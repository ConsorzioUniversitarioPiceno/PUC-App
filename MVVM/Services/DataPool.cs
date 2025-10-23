using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Plugin.Firebase.CloudMessaging;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Utilities;
using PUC.MVVM.Views.Student.StudentAccess;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Constants = PUC.MVVM.Utilities.Constants;

namespace PUC.MVVM.Services
{
    public partial class DataPool : ObservableObject, IDataPool
    {
        [ObservableProperty]
        private bool _isAppReady;

        [ObservableProperty]
        private Uri _endpoint;

        [ObservableProperty]
        private UtenteM _utente;

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private EnteM _ente;

        [ObservableProperty]
        private StudenteM _studente;

        [ObservableProperty]
        private PushNotificationM _push;

        public DataPool()
        {
            Utente = new UtenteM();

            Seller = new SellerM
            {
                Promoter = string.Empty,
                SelectedAttività = new AttivitàM
                {
                    NomeInsegna = string.Empty,
                    Categorie = new ObservableCollection<CategorieM>(),
                    SelectedCategoria = new CategorieM()
                    {
                        NomeCategoria = string.Empty,
                    },
                    FotoList = new ObservableCollection<MediaM>(),
                    NewOfferta = new OffertaM()
                    {
                        HasNoExpiration = false,
                        CanExpire = true,
                    },
                    SelectedOfferta = new OffertaM(),
                    OfferteList = new ObservableCollection<OffertaM>(),
                    NewNotifica = new NotificaM(),
                    NotificheList = new ObservableCollection<NotificaM>(),

                },
                NewAttività = new AttivitàM
                {
                    Categorie = new ObservableCollection<CategorieM>(),
                    SelectedCategoria = new CategorieM()
                    {
                        NomeCategoria = string.Empty,
                    },
                    FotoList = new ObservableCollection<MediaM>(),
                    OfferteList = new ObservableCollection<OffertaM>(),
                    NewNotifica = new NotificaM(),
                    NotificheList = new ObservableCollection<NotificaM>(),
                },
                Regolamento = new RegolamentoM(),
                Informativa = new InformativaM(),
            };

            Ente = new EnteM();
            Studente = new StudenteM();
            Push = new PushNotificationM();
        }

        #region Shared 

        public void ClearData()
        {
            Utente = new UtenteM();

            Seller = new SellerM
            {
                Promoter = string.Empty,
                SelectedAttività = new AttivitàM
                {
                    NomeInsegna = string.Empty,
                    Categorie = new ObservableCollection<CategorieM>(),
                    SelectedCategoria = new CategorieM()
                    {
                        NomeCategoria = string.Empty,
                    },
                    FotoList = new ObservableCollection<MediaM>(),
                    NewOfferta = new OffertaM()
                    {
                        HasNoExpiration = false,
                        CanExpire = true,
                    },
                    SelectedOfferta = new OffertaM(),
                    OfferteList = new ObservableCollection<OffertaM>(),
                    NewNotifica = new NotificaM(),
                    NotificheList = new ObservableCollection<NotificaM>(),

                },
                NewAttività = new AttivitàM
                {
                    Categorie = new ObservableCollection<CategorieM>(),
                    SelectedCategoria = new CategorieM()
                    {
                        NomeCategoria = string.Empty,
                    },
                    FotoList = new ObservableCollection<MediaM>(),
                    OfferteList = new ObservableCollection<OffertaM>(),
                    NewNotifica = new NotificaM(),
                    NotificheList = new ObservableCollection<NotificaM>(),
                },
                Regolamento = new RegolamentoM(),
                Informativa = new InformativaM(),
            };

            //Attività = new AttivitàM();
            //Offerta = new OffertaM();

            Ente = new EnteM();
            Studente = new StudenteM();
        }

        public async Task<Risposta> GetUrlRegolamento(string tipoAccount)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/esercenti/regolamento/esercente?{tipoAccount}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        switch (tipoAccount)
                        {
                            case "ESERCENTE":
                                Seller.Regolamento = JsonConvert.DeserializeObject<RegolamentoM>(objRisposta.Text);
                                break;

                            case "ENTE":
                                Ente.Regolamento = JsonConvert.DeserializeObject<RegolamentoM>(objRisposta.Text);
                                break;

                            case "STUDENTE":
                                Studente.Regolamento = JsonConvert.DeserializeObject<RegolamentoM>(objRisposta.Text);
                                break;

                        }
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetRegolamento", "1.0", ex.Message);

                return objRisposta;
            }
        }

        public async Task<Risposta> GetUrlInformativa(string tipoAccount)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/esercenti/informativa/esercente?{tipoAccount}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        switch (tipoAccount)
                        {
                            case "ESERCENTE":
                                Seller.Informativa = JsonConvert.DeserializeObject<InformativaM>(objRisposta.Text);
                                break;

                            case "ENTE":
                                Ente.Informativa = JsonConvert.DeserializeObject<InformativaM>(objRisposta.Text);
                                break;

                            case "STUDENTE":
                                Studente.Informativa = JsonConvert.DeserializeObject<InformativaM>(objRisposta.Text);
                                break;

                        }
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetRegolamento", "1.0", ex.Message);

                return objRisposta;
            }
        }

        public async Task<Risposta> Login(UtenteM utente)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                Utente = utente;

                var requestBody = new
                {
                    username = Utente.Username,
                    password = Utente.Password,
                    fcmToken = Utente.TokenFMC
                };

                string url = $"{Constants.BaseUrl}/api/auth";

                using (HttpClient client = new HttpClient())
                {
                    // Serializzazione del body della richiesta in formato JSON
                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Invio della richiesta POST
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        var responseObject = JsonConvert.DeserializeObject<UtenteM>(objRisposta.Text);

                        Utente.AuthToken = responseObject.AuthToken;
                        Utente.RefreshToken = responseObject.RefreshToken;
                        Utente.TipoAccount = responseObject.TipoAccount;

                        await SecureStorage.SetAsync("pucTipoAccount", Utente.TipoAccount);
                        await SecureStorage.SetAsync("pucAuthToken", Utente.AuthToken);
                        await SecureStorage.SetAsync("pucRefreshToken", Utente.RefreshToken);
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("Login", "1.1", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> RefreshToken(string refreshToken)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                var requestBody = new
                {
                    refresh = refreshToken
                };

                string url = $"{Constants.BaseUrl}/api/refresh";

                using (HttpClient client = new HttpClient())
                {

                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        var responseObject = JsonConvert.DeserializeObject<UtenteM>(objRisposta.Text);

                        Utente.AuthToken = responseObject.AuthToken;
                        Utente.RefreshToken = responseObject.RefreshToken;

                        await SecureStorage.SetAsync("pucAuthToken", Utente.AuthToken);
                        await SecureStorage.SetAsync("pucRefreshToken", Utente.RefreshToken);

                        await SettingsM.GetSettings();
                    }

                }
                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("RefreshToken", "1.0", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> Logout()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Esito)
                {
                    Utente = new UtenteM();

                    Seller = new SellerM
                    {
                        Promoter = string.Empty,
                        SelectedAttività = new AttivitàM
                        {
                            NomeInsegna = string.Empty,
                            Categorie = new ObservableCollection<CategorieM>(),
                            SelectedCategoria = new CategorieM()
                            {
                                NomeCategoria = string.Empty,
                            },
                            FotoList = new ObservableCollection<MediaM>(),
                            NewOfferta = new OffertaM()
                            {
                                HasNoExpiration = false,
                                CanExpire = true,
                            },
                            SelectedOfferta = new OffertaM(),
                            OfferteList = new ObservableCollection<OffertaM>(),

                        },
                        NewAttività = new AttivitàM
                        {
                            Categorie = new ObservableCollection<CategorieM>(),
                            SelectedCategoria = new CategorieM()
                            {
                                NomeCategoria = string.Empty,
                            },
                            FotoList = new ObservableCollection<MediaM>(),
                            OfferteList = new ObservableCollection<OffertaM>(),
                        },
                        Regolamento = new RegolamentoM(),
                        Informativa = new InformativaM(),
                    };
                }
                else if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;

            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("Logout", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/logout?token={Utente.TokenFMC}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("Logout", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> SendRecoveryEmail(string email)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/esercenti/recupero-password/{email}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("SendRecoveryEmail", "1.0", ex.Message);

                return objRisposta;
            }
        }

        public async Task<Risposta> DeleteAccount()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Esito)
                {
                    Utente = new UtenteM();

                    Seller = new SellerM
                    {
                        Promoter = string.Empty,
                        SelectedAttività = new AttivitàM
                        {
                            NomeInsegna = string.Empty,
                            Categorie = new ObservableCollection<CategorieM>(),
                            SelectedCategoria = new CategorieM()
                            {
                                NomeCategoria = string.Empty,
                            },
                            FotoList = new ObservableCollection<MediaM>()

                        },
                        NewAttività = new AttivitàM
                        {
                            Categorie = new ObservableCollection<CategorieM>(),
                            SelectedCategoria = new CategorieM()
                            {
                                NomeCategoria = string.Empty,
                            },
                            FotoList = new ObservableCollection<MediaM>()
                        },
                        Regolamento = new RegolamentoM(),
                        Informativa = new InformativaM(),
                    };
                }
                else if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;

            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("DeleteAccount", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/cancellazione-account";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("DeleteAccount", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region Seller 

        #region SellerAccesso

        public async Task<Risposta> LoadCategories(bool isSignUp)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                //string url = $"{Constants.BaseUrl}/api/esercenti/ListaCategoriaEsCom";
                string url = $"{Constants.BaseUrl}/api/esercenti/ListaCategoriaEsCom";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        var categorie = JsonConvert.DeserializeObject<ObservableCollection<CategorieM>>(objRisposta.Text);

                        if (isSignUp)
                        {
                            Seller.SelectedAttività.Categorie = categorie;
                        }
                        else
                        {
                            Seller.NewAttività.Categorie = categorie;
                            Seller.SelectedAttività.Categorie = categorie;
                        }
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadCategories", "1.0", ex.Message);

                return objRisposta;
            }
        }

        public async Task<Risposta> LoadPromoter()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/esercenti/lista-promoter";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        Seller.PromoterList = JsonConvert.DeserializeObject<ObservableCollection<string>>(objRisposta.Text);
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadUni", "", ex.Message);

                return objRisposta;
            }
        }

        public async Task<Risposta> CercaEsercente(string partitaIva)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/esercenti/VerificaPartitaIva?partitaIva={partitaIva}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        var tempSeller = JsonConvert.DeserializeObject<SellerM>(objRisposta.Text);

                        Seller.SelectedAttività.SelectedCategoria = null;
                        Seller.SelectedAttività.NomeInsegna = string.Empty;
                        Seller.Promoter = string.Empty;

                        if (tempSeller != null)
                        {
                            Seller.Username = tempSeller.Username;
                            Seller.PartitaIva = tempSeller.PartitaIva;
                            Seller.RagioneSociale = tempSeller.RagioneSociale;
                            Seller.Indirizzo = tempSeller.Indirizzo;
                            Seller.Provincia = tempSeller.Provincia;
                            Seller.Città = tempSeller.Città;
                            Seller.Cap = tempSeller.Cap;
                            Seller.Editabile = tempSeller.Editabile;

                            objRisposta.Esito = true;
                        }
                        else
                        {
                            objRisposta.Esito = false;
                            objRisposta.Errore = new Errore("CercaEsercente by P.IVA", "1.0", "Errore nella deserializzazione del venditore.");
                        }
                    }
                    else if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "409")
                    {
                        objRisposta.Errore.Messaggio = "P.IVA non trovata.";
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("CercaEsercente by P.IVA", "1.2", ex.Message);
            }

            return objRisposta;
        }

        public async Task<Risposta> RegistraEsercente()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                var requestBody = new
                {
                    informativaPrivacy = "true",
                    username = Seller.Username,
                    password = Seller.Password,
                    partitaIva = Seller.PartitaIva,
                    ragione_sociale = Seller.RagioneSociale.ToUpper(),
                    indirizzo = Seller.Indirizzo.ToUpper(),
                    citta = Seller.Città.ToUpper(),
                    provincia = Seller.Provincia.ToUpper(),
                    cap = Seller.Cap,
                    promoter = string.IsNullOrEmpty(Seller.Promoter) ? null : Seller.Promoter.ToUpper(),
                    insegna = string.IsNullOrEmpty(Seller.SelectedAttività.NomeInsegna) ? null : Seller.SelectedAttività.NomeInsegna.ToUpper(),
                    categoria = new { nomeCategoria = Seller.SelectedAttività.SelectedCategoria.NomeCategoria },
                    referente = Seller.Referente
                };

                // URL dell'endpoint
                string url = $"{Constants.BaseUrl}/api/esercenti/AddAnagrafica";

                using (HttpClient client = new HttpClient())
                {
                    // Serializzazione del body della richiesta in formato JSON
                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Invio della richiesta POST
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ConfermaDati", "1.1", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> CheckAttivazioneEsercente()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }

                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("CheckAttivazioneEsercente", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/esercenti/check-attivazione";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempSeller = JsonConvert.DeserializeObject<SellerM>(objRisposta.Text);

                            Seller.NotificaScadenza = tempSeller.NotificaScadenza;
                            Seller.GiorniScadenza = tempSeller.GiorniScadenza;
                        }
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("CheckAttivazioneEsercente", "1.0", ex.Message);

                }

                return objRisposta;
            }
        }

        #endregion

        #region SellerProfile

        public async Task<Risposta> LoadSeller()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }

                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadSeller", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/escom-anagrafica";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempSeller = JsonConvert.DeserializeObject<SellerM>(objRisposta.Text);

                            if (tempSeller != null)
                            {
                                Seller.Città = tempSeller.Città;
                                Seller.RagioneSociale = tempSeller.RagioneSociale;
                                Seller.Indirizzo = tempSeller.Indirizzo;
                                Seller.Provincia = tempSeller.Provincia;
                                Seller.Cap = tempSeller.Cap;
                                Seller.Referente = tempSeller.Referente;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadSeller", "1.0", ex.Message);

                }

                return objRisposta;
            }

        }

        public async Task<Risposta> ModifySeller()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ModifySeller", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        password = string.IsNullOrEmpty(Seller.Password) ? null : Seller.Password,
                        citta = Seller.Città.ToUpper(),
                        indirizzo = Seller.Indirizzo.ToUpper(),
                        provincia = Seller.Provincia.ToUpper(),
                        cap = Seller.Cap,
                        referente = Seller.Referente
                    };

                    string url = $"{Constants.BaseUrl}/api/insegne/modifica-anagrafica";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ModifySeller", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region SellerAttività
        public async Task<Risposta> LoadAttività()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Esito)
                {
                    await SelectAttività();
                }
                else if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();

                        if (objRisposta.Esito)
                        {
                            await SelectAttività();
                        }
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadAttività", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/escom_insegne";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            Seller.AttivitàList = JsonConvert.DeserializeObject<ObservableCollection<AttivitàM>>(objRisposta.Text);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadAttività", "1.0", ex.Message);
                }

                return objRisposta;
            }

            async Task SelectAttività()
            {
                string idSelectedAttivita = await SecureStorage.GetAsync("pucIdSelectedAttivita");

                if (!string.IsNullOrEmpty(idSelectedAttivita))
                {
                    // Trova l'attività corrispondente in Seller.AttivitàList
                    var selectedAttivita = Seller.AttivitàList.FirstOrDefault(a => a.IdInsegna == idSelectedAttivita);

                    if (selectedAttivita != null)
                    {
                        selectedAttivita.IsSelected = true;
                        // Imposta Seller.SelectedAttività
                        Seller.SelectedAttività = selectedAttivita;
                    }
                    else
                    {
                        // Se selectedAttivita è null ergo l'id dell'insegna non corrisponde con nessun id della lista, prendi il primo elemento di Seller.AttivitàList
                        if (Seller.AttivitàList.Any())
                        {
                            Seller.AttivitàList.First().IsSelected = true;
                            Seller.SelectedAttività = Seller.AttivitàList.First();

                            // Salva il suo IdInsegna come "idselectedattivita" nello SecureStorage
                            await SecureStorage.SetAsync("pucIdSelectedAttivita", Seller.SelectedAttività.IdInsegna);
                        }
                    }
                }
                else
                {
                    // Se non esiste "idselectedattivita", prendi il primo elemento di Seller.AttivitàList
                    if (Seller.AttivitàList.Any())
                    {
                        Seller.AttivitàList.First().IsSelected = true;
                        Seller.SelectedAttività = Seller.AttivitàList.First();

                        // Salva il suo IdInsegna come "idselectedattivita" nello SecureStorage
                        await SecureStorage.SetAsync("pucIdSelectedAttivita", Seller.SelectedAttività.IdInsegna);
                    }
                }
            }

        }

        public async Task<Risposta> GetDetailAttività()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetDetailAttività", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/escom-insegna/{Seller.SelectedAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempSeller = JsonConvert.DeserializeObject<AttivitàM>(objRisposta.Text);

                            if (tempSeller != null)
                            {
                                // Deserializza la lista di immagini dal JSON
                                var jsonResponse = JObject.Parse(objRisposta.Text);
                                var fotoListJson = jsonResponse["escomInsegneFoto"] as JArray;

                                if (fotoListJson != null)
                                {
                                    tempSeller.FotoList = new ObservableCollection<MediaM>();

                                    foreach (var fotoJson in fotoListJson)
                                    {
                                        var media = new MediaM
                                        {
                                            Base64String = (string)fotoJson["immagine"],
                                            IsLogo = (bool)fotoJson["isLogo"],
                                            FileName = $"image_{fotoJson["id"]}.{fotoJson["estensione"]}",
                                            ImageFile = Base64Converter.ConvertBase64ToImageSource((string)fotoJson["immagine"])
                                        };

                                        if (media.IsLogo)
                                        {
                                            tempSeller.Logo = media;
                                        }
                                        else
                                        {
                                            tempSeller.FotoList.Add(media);
                                        }
                                    }
                                }

                                var categoria = tempSeller.SelectedCategoria;
                                Seller.SelectedAttività = tempSeller;
                                Seller.SelectedAttività.SelectedCategoria = categoria;
                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("GetDetailAttività", "1.0", "Errore nella deserializzazione dell'attività.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("GetDetailAttività", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> AddAttività()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AddAttività", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        nomeInsegna = Seller.NewAttività.NomeInsegna,
                        sitoWeb = string.IsNullOrEmpty(Seller.NewAttività.SitoWeb) ? string.Empty : Seller.NewAttività.SitoWeb,
                        facebook = string.IsNullOrEmpty(Seller.NewAttività.Facebook) ? string.Empty : Seller.NewAttività.Facebook,
                        telefono = string.IsNullOrEmpty(Seller.NewAttività.Telefono) ? string.Empty : Seller.NewAttività.Telefono,
                        whatsapp = string.IsNullOrEmpty(Seller.NewAttività.WhatsApp) ? string.Empty : Seller.NewAttività.WhatsApp,
                        descrizione = Seller.NewAttività.Descrizione,
                        nome_categoria = Seller.NewAttività.SelectedCategoria.NomeCategoria,
                        email = string.IsNullOrEmpty(Seller.NewAttività.Email) ? string.Empty : Seller.NewAttività.Email,
                        instagram = string.IsNullOrEmpty(Seller.NewAttività.Instagram) ? string.Empty : Seller.NewAttività.Instagram,
                        citta = Seller.NewAttività.Città,
                        cap = Seller.NewAttività.Cap,
                        indirizzo = Seller.NewAttività.Indirizzo,
                        latitudine = Seller.NewAttività.Latitudine,
                        longitudine = Seller.NewAttività.Longitudine,
                        logo = Seller.NewAttività.Logo != null ? new
                        {
                            immagine = Seller.NewAttività.Logo.Base64String,
                            isLogo = Seller.NewAttività.Logo.IsLogo,
                            nome = Seller.NewAttività.Logo.FileName
                        } : null,
                        foto = Seller.NewAttività.FotoList != null && Seller.NewAttività.FotoList.Any() ? Seller.NewAttività.FotoList.Select(foto => new
                        {
                            immagine = foto.Base64String,
                            isLogo = foto.IsLogo,
                            nome = foto.FileName
                        }).ToList()
                       : null
                    };

                    string url = $"{Constants.BaseUrl}/api/insegne/aggiungi_insegna";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("AddAttività", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> ModifyAttività()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ModifyAttività", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        id = Seller.SelectedAttività.IdInsegna,
                        nomeInsegna = Seller.SelectedAttività.NomeInsegna,
                        sitoWeb = Seller.SelectedAttività.SitoWeb,
                        facebook = Seller.SelectedAttività.Facebook,
                        telefono = Seller.SelectedAttività.Telefono,
                        whatsapp = Seller.SelectedAttività.WhatsApp,
                        descrizione = Seller.SelectedAttività.Descrizione,
                        nome_categoria = Seller.SelectedAttività.SelectedCategoria?.NomeCategoria,
                        email = Seller.SelectedAttività.Email,
                        instagram = Seller.SelectedAttività.Instagram,
                        citta = Seller.SelectedAttività.Città,
                        indirizzo = Seller.SelectedAttività.Indirizzo,
                        cap = Seller.SelectedAttività.Cap,
                        latitudine = Seller.SelectedAttività.Latitudine,
                        longitudine = Seller.SelectedAttività.Longitudine,
                        logo = Seller.SelectedAttività.Logo != null ? new
                        {
                            immagine = Seller.SelectedAttività.Logo.Base64String,
                            isLogo = Seller.SelectedAttività.Logo.IsLogo,
                            nome = Seller.SelectedAttività.Logo.FileName
                        } : null,
                        foto = Seller.SelectedAttività.FotoList?.Select(foto => new
                        {
                            immagine = foto.Base64String,
                            isLogo = foto.IsLogo,
                            nome = foto.FileName
                        }).ToList()
                    };

                    string url = $"{Constants.BaseUrl}/api/insegne/modifica-insegna";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ModifyAttività", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> DeleteAttività(AttivitàM deletableAttività)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Esito)
                {
                    Seller.AttivitàList.Remove(deletableAttività);
                }
                else if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();

                        if (objRisposta.Esito)
                        {
                            Seller.AttivitàList.Remove(deletableAttività);
                        }
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;

            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("DeleteAttività", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/elimina_insegna/{deletableAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("DeleteAttività", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> GetDetailPreview()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetDetailPreview", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/info-insegna/{Seller.SelectedAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempActivity = JsonConvert.DeserializeObject<AttivitàM>(objRisposta.Text);

                            if (tempActivity != null)
                            {
                                var jsonResponse = JObject.Parse(objRisposta.Text);

                                var offerteListJson = jsonResponse["escomInsegnaOfferte"] as JArray;
                                if (offerteListJson != null)
                                {
                                    tempActivity.OfferteWoSList = new ObservableCollection<OffertaM>();
                                    tempActivity.OfferteWSList = new ObservableCollection<OffertaM>();

                                    foreach (var offertaJson in offerteListJson)
                                    {
                                        var offerta = new OffertaM
                                        {
                                            IdOfferta = (string?)offertaJson["id"],
                                            Titolo = (string?)offertaJson["titolo"],
                                            Descrizione = (string?)offertaJson["descrizione"],
                                            DataInizio = (DateTime?)offertaJson["dataInizio"],
                                            DataFine = (DateTime?)offertaJson["dataScadenza"],
                                            IsOmaggio = (bool)offertaJson["omaggio"],
                                            ScontoEuro = (string?)offertaJson["scontoValore"],
                                            ScontoPercentuale = (string?)offertaJson["scontoX100"],
                                        };

                                        if (offerta.DataFine == null)
                                        {
                                            tempActivity.OfferteWoSList.Add(offerta);
                                        }
                                        else
                                        {
                                            tempActivity.OfferteWSList.Add(offerta);
                                        }
                                    }
                                }

                                Seller.SelectedAttività = tempActivity;
                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("GetDetailPreview", "1.0", "Errore nella deserializzazione dell'attività.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("GetDetailPreview", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> GetFotoPreview()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetFotoPreview", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/foto-insegna/{Seller.SelectedAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            AttivitàM tempActivity = new AttivitàM();

                            if (tempActivity != null)
                            {
                                var fotoListJson = JArray.Parse(objRisposta.Text);
                                if (fotoListJson != null)
                                {
                                    tempActivity.FotoList = new ObservableCollection<MediaM>();

                                    foreach (var fotoJson in fotoListJson)
                                    {
                                        var media = new MediaM
                                        {
                                            IsLogo = (bool)fotoJson["isLogo"],
                                            ImageFile = Base64Converter.ConvertBase64ToImageSource((string?)fotoJson["immagine"])
                                        };

                                        if (media.IsLogo)
                                        {
                                            tempActivity.Logo = media;
                                        }
                                        else
                                        {
                                            tempActivity.FotoList.Add(media);
                                        }
                                    }
                                }

                                if (tempActivity.Logo == null)
                                {
                                    tempActivity.Logo = new MediaM
                                    {
                                        IsLogo = true,
                                        ImageFile = ImageSource.FromFile("nologo_image.png")
                                    };
                                }

                                if (tempActivity.FotoList == null || tempActivity.FotoList.Count == 0)
                                {
                                    tempActivity.FotoList = new ObservableCollection<MediaM>
                                    {
                                        new MediaM
                                        {
                                            IsLogo = false,
                                            ImageFile = ImageSource.FromFile("nologo_image.png")
                                        }
                                    };
                                }

                                Seller.SelectedAttività.Logo = tempActivity.Logo;
                                Seller.SelectedAttività.FotoList = tempActivity.FotoList;
                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("GetFotoPreview", "1.0", "Errore nella deserializzazione dell'attività.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("GetFotoPreview", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region SellerQrCode

        public async Task<Risposta> VerifyQrCodeSeller(string scannedQrCode)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("VerifyQrCodeSeller", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/check-qr?qr={scannedQrCode}&idI={Seller.SelectedAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("VerifyQrCodeSeller", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region SellerOfferte

        public async Task<Risposta> LoadOfferte(int page = 0, int size = 10, bool scadute = false, string chiave = "", string sort = "")
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadOfferte", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/lista_offerte?page={page}&size={size}&idInsegna={Seller.SelectedAttività.IdInsegna}&scadute={scadute}&ricerca={chiave}&sort={sort}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var jsonResponse = JObject.Parse(objRisposta.Text);
                            var contentArray = jsonResponse["content"]?.ToString();

                            // Deserializza i nuovi elementi
                            var nuoveOfferte = JsonConvert.DeserializeObject<ObservableCollection<OffertaM>>(contentArray);
                            objRisposta.Risultato = nuoveOfferte;

                            // Se prima pagina, inizializza la lista (se necessario)
                            if (page == 0)
                            {
                                Seller.SelectedAttività.OfferteList = nuoveOfferte ?? new ObservableCollection<OffertaM>();
                            }
                            // Se pagina successiva, aggiungi i nuovi elementi alla lista esistente
                            else if (nuoveOfferte != null && nuoveOfferte.Count > 0)
                            {
                                if (Seller.SelectedAttività.OfferteList == null)
                                    Seller.SelectedAttività.OfferteList = new ObservableCollection<OffertaM>();

                                foreach (var offerta in nuoveOfferte)
                                {
                                    Seller.SelectedAttività.OfferteList.Add(offerta);
                                }
                            }

                            foreach (var offerta in Seller.SelectedAttività.OfferteList)
                            {
                                if (offerta.DataFine != null && offerta.DataFine < DateTime.Today)
                                {
                                    offerta.OffertaColor = "#FF0000 ";
                                }
                                else
                                {
                                    offerta.OffertaColor = "#1A2A48";
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadOfferte", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> AddOfferta()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AddOfferta", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        idInsegna = Seller.SelectedAttività.IdInsegna,
                        nomeInsegna = Seller.SelectedAttività.NomeInsegna,
                        dataInizio = Seller.SelectedAttività.NewOfferta.DataInizio?.ToString("yyyy-MM-dd"),
                        dataScadenza = Seller.SelectedAttività.NewOfferta.DataFine?.ToString("yyyy-MM-dd"),
                        notifica = Seller.SelectedAttività.NewOfferta.SendNotifica,
                        omaggio = Seller.SelectedAttività.NewOfferta.IsOmaggio,
                        scontoValore = string.IsNullOrEmpty(Seller.SelectedAttività.NewOfferta.ScontoEuro) ? null : Seller.SelectedAttività.NewOfferta.ScontoEuro,
                        scontoX100 = string.IsNullOrEmpty(Seller.SelectedAttività.NewOfferta.ScontoPercentuale) ? null : Seller.SelectedAttività.NewOfferta.ScontoPercentuale,
                        titolo = Seller.SelectedAttività.NewOfferta.Titolo,
                        descrizione = Seller.SelectedAttività.NewOfferta.Descrizione
                    };

                    string url = $"{Constants.BaseUrl}/api/insegne/aggiungi_offerta";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("AddOfferta", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> ModifyOfferta()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AddOfferta", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        dataInizio = Seller.SelectedAttività.SelectedOfferta.DataInizio?.ToString("yyyy-MM-dd"),
                        dataScadenza = Seller.SelectedAttività.SelectedOfferta.DataFine?.ToString("yyyy-MM-dd"),
                        notifica = false,
                        omaggio = Seller.SelectedAttività.SelectedOfferta.IsOmaggio,
                        scontoValore = string.IsNullOrEmpty(Seller.SelectedAttività.SelectedOfferta.ScontoEuro) ? null : Seller.SelectedAttività.SelectedOfferta.ScontoEuro,
                        scontoX100 = string.IsNullOrEmpty(Seller.SelectedAttività.SelectedOfferta.ScontoPercentuale) ? null : Seller.SelectedAttività.SelectedOfferta.ScontoPercentuale,
                        titolo = Seller.SelectedAttività.SelectedOfferta.Titolo,
                        descrizione = Seller.SelectedAttività.SelectedOfferta.Descrizione
                    };

                    string url = $"{Constants.BaseUrl}/api/insegne/modifica_offerta/{Seller.SelectedAttività.SelectedOfferta.IdOfferta}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("AddOfferta", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> DeleteOfferta(OffertaM deletableOfferta)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";

                    }
                }

                return objRisposta;

            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("DeleteOfferta", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/elimina_offerta/{deletableOfferta.IdOfferta}/{Seller.SelectedAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            Seller.SelectedAttività.OfferteList.Remove(deletableOfferta);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("DeleteOfferta", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region SellerNotifiche

        public async Task<Risposta> LoadNotifiche(int page = 0, int size = 10, string chiave = "")
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadNotifiche", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/seleziona-notifiche?page={page}&size={size}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var jsonResponse = JObject.Parse(objRisposta.Text);
                            var contentArray = jsonResponse["content"]?.ToString();

                            // Deserializza i nuovi elementi
                            var nuoveNotifiche = JsonConvert.DeserializeObject<ObservableCollection<NotificaM>>(contentArray);
                            objRisposta.Risultato = nuoveNotifiche;

                            if (page == 0)
                            {
                                if (nuoveNotifiche != null && nuoveNotifiche.Any())
                                {
                                    foreach (var n in nuoveNotifiche)
                                    {
                                        if (DateTime.TryParse(n.DataOraInvioRaw, out var dt))
                                        {
                                            n.DataInvio = dt.Date;
                                            n.OraInvio = dt.TimeOfDay;
                                        }
                                    }

                                    Seller.SelectedAttività.NotificheList = nuoveNotifiche;
                                }
                                else Seller.SelectedAttività.NotificheList = new ObservableCollection<NotificaM>();
                            }
                            else if (nuoveNotifiche != null && nuoveNotifiche.Count > 0)
                            {
                                Seller.SelectedAttività.NotificheList ??= new ObservableCollection<NotificaM>();

                                foreach (var n in nuoveNotifiche)
                                {
                                    if (DateTime.TryParse(n.DataOraInvioRaw, out var dt))
                                    {
                                        n.DataInvio = dt.Date;
                                        n.OraInvio = dt.TimeOfDay;
                                    }

                                    Seller.SelectedAttività.NotificheList.Add(n);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadNotifiche", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> AddNotifica()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AddNotifica", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        idInsegna = Seller.SelectedAttività.IdInsegna,
                        nome = Seller.SelectedAttività.NomeInsegna,
                        titolo = Seller.SelectedAttività.NewNotifica.Titolo,
                        corpo = Seller.SelectedAttività.NewNotifica.Descrizione,
                        oraDiInvio = $"{Seller.SelectedAttività.NewNotifica.DataInvio:yyyy-MM-dd}T{Seller.SelectedAttività.NewNotifica.OraInvio}",
                    };

                    string url = $"{Constants.BaseUrl}/api/insegne/notifica";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("AddNotifica", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> ModifyNotifica()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ModifyNotifica", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        titolo = Seller.SelectedAttività.SelectedNotifica.Titolo,
                        corpo = Seller.SelectedAttività.SelectedNotifica.Descrizione,
                        oraDiInvio = $"{Seller.SelectedAttività.SelectedNotifica.DataInvio:yyyy-MM-dd}T{Seller.SelectedAttività.SelectedNotifica.OraInvio}",
                    };

                    string url = $"{Constants.BaseUrl}/api/insegne/modifica-notifica/{Seller.SelectedAttività.SelectedNotifica.IdNotifica}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ModifyNotifica", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> DeleteNotifica(NotificaM deletableNotifica)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";

                    }
                }

                return objRisposta;

            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("DeleteNotifica", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/elimina-notifica/{deletableNotifica.IdNotifica}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            Seller.SelectedAttività.NotificheList.Remove(deletableNotifica);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("DeleteNotifica", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region SellerStatistics

        public async Task<Risposta> LoadStatistics()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadNotifiche", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/insegne/statistiche/{Seller.SelectedAttività.IdInsegna}?da={Seller.SelectedAttività.Statistics.DataInizio:yyyy-MM-ddTHH:mm}&a={Seller.SelectedAttività.Statistics.DataFine:yyyy-MM-ddTHH:mm}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var stat = JsonConvert.DeserializeObject<StatisticsM>(objRisposta.Text);

                            if(stat != null)
                            {
                                Seller.SelectedAttività.Statistics.MediaFeedBack = stat.MediaFeedBack?.Substring(0, Math.Min(3, stat.MediaFeedBack.Length));
                                Seller.SelectedAttività.Statistics.NumeroFeedBack = stat.NumeroFeedBack;
                                Seller.SelectedAttività.Statistics.NumeroTransazioni = stat.NumeroTransazioni;
                                Seller.SelectedAttività.Statistics.NumeroTransazioniTot = stat.NumeroTransazioniTot;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadNotifiche", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #endregion

        #region Ente 

        #region EnteAccess

        public async Task<Risposta> CercaEnte(string codiceFiscale)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/enti/invia-candidatura/{codiceFiscale}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    var jsonData = JObject.Parse(objRisposta.Text)?["data"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(jsonData)) Ente = JsonConvert.DeserializeObject<EnteM>(jsonData);
                    Ente.CodiceFiscale = codiceFiscale;
                    Ente.StatoCandidatura = JObject.Parse(objRisposta.Text)?["esito"]?.ToString() ?? string.Empty;

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("CercaEsercente by P.IVA", "1.2", ex.Message);
            }

            return objRisposta;
        }

        public async Task<Risposta> InviaCandidatura()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                var requestBody = new
                {
                    codiceFiscale = Ente.CodiceFiscale,
                    nome = Ente.Nome,
                    descrizione = Ente.Descrizione,
                    indirizzo = Ente.Indirizzo,
                    email = Ente.EmailReferente,
                    numeroTelefono = Ente.Telefono
                };

                // URL dell'endpoint
                string url = $"{Constants.BaseUrl}/api/enti/inserisci-candidatura";

                using (HttpClient client = new HttpClient())
                {
                    // Serializzazione del body della richiesta in formato JSON
                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Invio della richiesta POST
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("InviaCandidatura", "", ex.Message);
                return objRisposta;
            }
        }

        #endregion

        #region EnteEventi

        public async Task<Risposta> LoadEventi(int page = 0, int size = 10, string chiave = "", string sort = "")
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadEventi", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/ente/lista-eventi?page={page}&size={size}&sort={sort}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var jsonResponse = JObject.Parse(objRisposta.Text);
                            var contentArray = jsonResponse["content"]?.ToString();

                            // Deserializza i nuovi elementi
                            var nuoviEventi = JsonConvert.DeserializeObject<ObservableCollection<EventoM>>(contentArray);
                            objRisposta.Risultato = nuoviEventi;

                            // Se prima pagina, inizializza la lista (se necessario)
                            if (page == 0)
                            {
                                Ente.EventiList = nuoviEventi ?? new ObservableCollection<EventoM>();
                            }
                            // Se pagina successiva, aggiungi i nuovi elementi alla lista esistente
                            else if (nuoviEventi != null && nuoviEventi.Count > 0)
                            {
                                if (Ente.EventiList == null)
                                    Ente.EventiList = new ObservableCollection<EventoM>();

                                foreach (var evento in nuoviEventi)
                                {
                                    Ente.EventiList.Add(evento);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadEventi", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> AddEvento()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AddEvento", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        nomeEnte = Ente.Nome,
                        immagine = Ente.NewEvento.Foto != null ? Ente.NewEvento.Foto.Base64String : null,
                        luogo = Ente.NewEvento.Location,
                        latitudine = Ente.NewEvento.Latitudine,
                        longitudine = Ente.NewEvento.Longitudine,
                        descrizione = Ente.NewEvento.Descrizione,
                        titolo = Ente.NewEvento.Titolo,
                        costoEvento = string.IsNullOrEmpty(Ente.NewEvento.PrezzoEvento) ? null : Ente.NewEvento.PrezzoEvento,
                        omaggio = Ente.NewEvento.IsOmaggio,
                        scontoValore = Ente.NewEvento.IsEuro && !string.IsNullOrWhiteSpace(Ente.NewEvento.ScontoEuro) ? Ente.NewEvento.ScontoEuro : null,
                        scontoX100 = Ente.NewEvento.IsPercentage && !string.IsNullOrWhiteSpace(Ente.NewEvento.ScontoPercentuale) ? Ente.NewEvento.ScontoPercentuale : null,
                        numeroPosti = Ente.NewEvento.HasLimitedSeats ? Ente.NewEvento.TotalSeats : null,
                        inviaNotifica = Ente.NewEvento.SendNotifica,
                        dataInizio = Ente.NewEvento.IsSingleDay ? Ente.NewEvento.Data.Date.Add(Ente.NewEvento.Orario ?? TimeSpan.Zero).ToString("yyyy-MM-dd'T'HH:mm")
                                   : Ente.NewEvento.Data.ToString("yyyy-MM-dd'T'00:00"),
                        dataFine = Ente.NewEvento.IsSingleDay ? null : Ente.NewEvento.DataFine?.Date.ToString("yyyy-MM-dd'T'00:00:00"),
                        chiusure = Ente.NewEvento.Chiusure != null ? Ente.NewEvento.Chiusure.Select(d => d.ToString("yyyy-MM-dd")).ToArray() : Array.Empty<string>()
                    };

                    string url = $"{Constants.BaseUrl}/api/ente/inserimento-evento";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("AddEvento", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> GetDetailEvento()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetDetailEvento", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/ente/info-evento/{Ente.SelectedEvento.IdEvento}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var evento = JsonConvert.DeserializeObject<EventoM>(objRisposta.Text);

                            if (evento != null)
                            {
                                Ente.SelectedEvento = evento;

                                if (!string.IsNullOrEmpty(Ente.SelectedEvento.ImmagineBase64))
                                {
                                    Ente.SelectedEvento.Foto = new MediaM
                                    {
                                        Base64String = Ente.SelectedEvento.ImmagineBase64,
                                        ImageFile = Base64Converter.ConvertBase64ToImageSource(Ente.SelectedEvento.ImmagineBase64)
                                    };
                                }

                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("GetDetailEvento", "1.0", "Errore nella deserializzazione dell'attività.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("GetDetailEvento", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> ModifyEvento()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ModifyEvento", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        immagine = Ente.SelectedEvento.Foto != null ? Ente.SelectedEvento.Foto.Base64String : null,
                        luogo = Ente.SelectedEvento.Location,
                        latitudine = Ente.SelectedEvento.Latitudine,
                        longitudine = Ente.SelectedEvento.Longitudine,
                        descrizione = Ente.SelectedEvento.Descrizione,
                        titolo = Ente.SelectedEvento.Titolo,
                        costoEvento = string.IsNullOrEmpty(Ente.SelectedEvento.PrezzoEvento) ? null : Ente.SelectedEvento.PrezzoEvento,
                        omaggio = Ente.SelectedEvento.IsOmaggio,
                        scontoValore = Ente.SelectedEvento.IsEuro && !string.IsNullOrWhiteSpace(Ente.SelectedEvento.ScontoEuro) ? Ente.SelectedEvento.ScontoEuro : "",
                        scontoX100 = Ente.SelectedEvento.IsPercentage && !string.IsNullOrWhiteSpace(Ente.SelectedEvento.ScontoPercentuale) ? Ente.SelectedEvento.ScontoPercentuale : "",
                        numeroPosti = Ente.SelectedEvento.HasLimitedSeats ? Ente.SelectedEvento.TotalSeats : "0",
                        inviaNotifica = Ente.SelectedEvento.SendNotifica,
                        dataInizio = Ente.SelectedEvento.IsSingleDay ? Ente.SelectedEvento.Data.Date.Add(Ente.SelectedEvento.Orario ?? TimeSpan.Zero).ToString("yyyy-MM-dd'T'HH:mm")
                                   : Ente.SelectedEvento.Data.ToString("yyyy-MM-dd'T'00:00"),
                        dataFine = Ente.SelectedEvento.IsSingleDay ? null : Ente.SelectedEvento.DataFine?.Date.ToString("yyyy-MM-dd'T'00:00:00"),
                        chiusure = Ente.SelectedEvento.Chiusure != null ? Ente.SelectedEvento.Chiusure.Select(d => d.ToString("yyyy-MM-dd")).ToArray() : Array.Empty<string>()
                    };

                    string url = $"{Constants.BaseUrl}/api/ente/modifica-evento/{Ente.SelectedEvento.IdEvento}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ModifyEvento", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> DeleteEvento(EventoM deletableEvento)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";

                    }
                }

                return objRisposta;

            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("DeleteEvento", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/ente/cancella-evento/{deletableEvento.IdEvento}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            Ente.EventiList.Remove(deletableEvento);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("DeleteEvento", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region EnteQrCode

        public async Task<Risposta> VerifyQrCodeEnte(string scannedQrCode)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("VerifyQrCodeEnte", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/enti/check-qr?qr={scannedQrCode}&idI={Ente.IdEnte}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("VerifyQrCodeEnte", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region EnteNotifiche

        public async Task<Risposta> LoadNotificheEnte(int page = 0, int size = 10, string chiave = "")
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadNotificheEnte", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/ente/seleziona-notifiche?page={page}&size={size}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var jsonResponse = JObject.Parse(objRisposta.Text);
                            var contentArray = jsonResponse["content"]?.ToString();

                            // Deserializza i nuovi elementi
                            var nuoveNotifiche = JsonConvert.DeserializeObject<ObservableCollection<NotificaM>>(contentArray);
                            objRisposta.Risultato = nuoveNotifiche;

                            if (page == 0)
                            {
                                if (nuoveNotifiche != null && nuoveNotifiche.Any())
                                {
                                    foreach (var n in nuoveNotifiche)
                                    {
                                        if (DateTime.TryParse(n.DataOraInvioRaw, out var dt))
                                        {
                                            n.DataInvio = dt.Date;
                                            n.OraInvio = dt.TimeOfDay;
                                        }
                                    }

                                    Ente.NotificheList = nuoveNotifiche;
                                }
                                else Ente.NotificheList = new ObservableCollection<NotificaM>();
                            }
                            else if (nuoveNotifiche != null && nuoveNotifiche.Count > 0)
                            {
                                Ente.NotificheList ??= new ObservableCollection<NotificaM>();

                                foreach (var n in nuoveNotifiche)
                                {
                                    if (DateTime.TryParse(n.DataOraInvioRaw, out var dt))
                                    {
                                        n.DataInvio = dt.Date;
                                        n.OraInvio = dt.TimeOfDay;
                                    }

                                    Ente.NotificheList.Add(n);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadNotificheEnte", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> AddNotificaEnte()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AddNotificaEnte", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        nome = Ente.Nome,
                        titolo = Ente.NewNotifica.Titolo,
                        corpo = Ente.NewNotifica.Descrizione,
                        oraDiInvio = $"{Ente.NewNotifica.DataInvio:yyyy-MM-dd}T{Ente.NewNotifica.OraInvio}",
                    };

                    string url = $"{Constants.BaseUrl}/api/ente/notifica";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("AddNotificaEnte", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> ModifyNotificaEnte()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ModifyNotificaEnte", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        titolo = Ente.SelectedNotifica.Titolo,
                        corpo = Ente.SelectedNotifica.Descrizione,
                        oraDiInvio = $"{Ente.SelectedNotifica.DataInvio:yyyy-MM-dd}T{Ente.SelectedNotifica.OraInvio}",
                    };

                    string url = $"{Constants.BaseUrl}/api/ente/modifica-notifica/{Ente.SelectedNotifica.IdNotifica}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ModifyNotificaEnte", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> DeleteNotificaEnte(NotificaM deletableNotifica)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";

                    }
                }

                return objRisposta;

            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("DeleteNotificaEnte", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/ente/elimina-notifica/{deletableNotifica.IdNotifica}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            Ente.NotificheList.Remove(deletableNotifica);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("DeleteNotificaEnte", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region EnteProfile

        public async Task<Risposta> LoadEnte()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }

                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadEnte", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/ente/info-ente";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempEnte = JsonConvert.DeserializeObject<EnteM>(objRisposta.Text);

                            if (tempEnte != null)
                            {
                                Ente.Nome = tempEnte.Nome;
                                Ente.Username = tempEnte.Username;
                                Ente.Telefono = tempEnte.Telefono;
                                Ente.CodiceFiscale = tempEnte.CodiceFiscale;
                                Ente.EmailReferente = tempEnte.EmailReferente;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadEnte", "", ex.Message);
                }

                return objRisposta;
            }

        }

        public async Task<Risposta> ModifyEnte()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ModifyEnte", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        password = Ente.Password,
                        numeroTelefono = Ente.Telefono,
                        email = Ente.EmailReferente
                    };

                    string url = $"{Constants.BaseUrl}/api/ente/modifica-ente";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ModifyEnte", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #endregion

        #region Student

        #region StudentAccess
        public async Task<Risposta> LoadUni()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/studenti/seleziona-universita";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        Studente.UniList = JsonConvert.DeserializeObject<ObservableCollection<UniversitàM>>(objRisposta.Text);
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadUni", "", ex.Message);

                return objRisposta;
            }
        }

        public async Task<Risposta> RichiediOTP(string email)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/studenti/richiesta-otp/{email}";

                using (HttpClient client = new HttpClient())
                {
                    // Invio della richiesta POST
                    HttpResponseMessage response = await client.PostAsync(url, null);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("RichiediOTP", "", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> ValidaOTP(string otp, string email)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/studenti/validazione-otp?otp={otp}&email={email}";

                using (HttpClient client = new HttpClient())
                {
                    // Invio della richiesta POST
                    HttpResponseMessage response = await client.PostAsync(url, null);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ValidaOTP", "", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> RegistraStudente()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                var requestBody = new
                {
                    email = Studente.Email,
                    nome = Studente.Nome,
                    cognome = Studente.Cognome,
                    password = Studente.Password,
                    idUniversita = Studente.SelectedUni?.IdUniversità,
                    privacy = Studente.Privacy
                };


                // URL dell'endpoint
                string url = $"{Constants.BaseUrl}/api/studenti/registra-studente";

                using (HttpClient client = new HttpClient())
                {
                    // Serializzazione del body della richiesta in formato JSON
                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Invio della richiesta POST
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("RegistraStudente", "", ex.Message);
                return objRisposta;
            }
        }

        #endregion

        #region StudentHome
        public async Task<Risposta> LoadStudente()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }

                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadStudente", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/info-studente";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempStud = JsonConvert.DeserializeObject<StudenteM>(objRisposta.Text);

                            if (tempStud != null)
                            {
                                Studente.IdStudente = tempStud.IdStudente;
                                Studente.DataDiNascita = tempStud.DataDiNascita;
                                Studente.Nome = tempStud.Nome;
                                Studente.Cognome = tempStud.Cognome;
                                Studente.Indirizzo = tempStud.Indirizzo;
                                Studente.Citta = tempStud.Citta;
                                Studente.Nazione = tempStud.Nazione;
                                Studente.Telefono = tempStud.Telefono;
                                Studente.Privacy = tempStud.Privacy;
                                Studente.SelectedUni = tempStud.SelectedUni;
                                Studente.Email = tempStud.Email;
                                Studente.CorsoDiLaurea = tempStud.CorsoDiLaurea;
                                Studente.AltroCorsoDiLaurea = tempStud.AltroCorsoDiLaurea;

                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadStudente", "1.0", ex.Message);
                }

                return objRisposta;
            }

        }

        public async Task<Risposta> LoadBacheca()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadBacheca", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/bacheca-transazioni";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            Studente.FeedbackList = JsonConvert.DeserializeObject<ObservableCollection<FeedbackM>>(objRisposta.Text) ?? new ObservableCollection<FeedbackM>();

                            Studente.NotificationNumber = Studente.FeedbackList.Count;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadBacheca", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> SendFeedback()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("SendFeedback", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {

                    string url = $"{Constants.BaseUrl}/api/studente/inserisci-feedback/{Studente.Feedback.Id}/{Studente.Feedback.Valutazione}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, null);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("SendFeedback", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> LoadCategorieStudente()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }

                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadStudente", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/seleziona-categorie/{Studente.IdStudente}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var categorie = JsonConvert.DeserializeObject<ObservableCollection<CategorieM>>(objRisposta.Text);

                            var preferiti = new CategorieM
                            {
                                IdCategoria = 0,
                                NomeCategoria = "Preferiti",
                                IsVisible = false
                            };

                            categorie.Insert(0, preferiti);
                            Studente.CategorieList = categorie;
                        }
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadStudente", "1.0", ex.Message);
                }

                return objRisposta;
            }

        }

        public async Task<Risposta> LoadAttivitàStud(int page = 0, int size = 20, string chiave = "")
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadAttivitàStud", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/lista-insegne?page={page}&size={size}&id={Studente.IdStudente}&idCategoria={Studente.SelectedCategoria.IdCategoria}&cerca={chiave}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var jsonResponse = JObject.Parse(objRisposta.Text);
                            var contentArray = jsonResponse["content"] as JArray;

                            ObservableCollection<AttivitàM> nuoveAttività = new();

                            foreach (var item in contentArray)
                            {
                                var attività = new AttivitàM
                                {
                                    IdInsegna = item["id"]?.ToString(),
                                    NomeInsegna = item["nomeInsegna"]?.ToString(),
                                    Città = item["citta"]?.ToString(),
                                    Logo = null,
                                    SelectedOfferta = new OffertaM()
                                };

                                if (item["logo"] != null && item["logo"].Type == JTokenType.String)
                                {
                                    var media = new MediaM
                                    {
                                        ImageFile = Base64Converter.ConvertBase64ToImageSource(item["logo"]!.ToString())
                                    };
                                    attività.Logo = media;
                                }
                                else
                                {
                                    attività.Logo = new MediaM
                                    {
                                        ImageFile = ImageSource.FromFile("nologo_image.png")
                                    };
                                }

                                // Gestione offerta se presente
                                if (item["offerta"] != null && item["offerta"].Type == JTokenType.Object)
                                {
                                    var offerta = item["offerta"];
                                    attività.SelectedOfferta = new OffertaM
                                    {
                                        Titolo = offerta["titolo"]?.ToString() ?? string.Empty,
                                        Descrizione = offerta["descrizione"]?.ToString() ?? string.Empty,
                                        IsOmaggio = offerta["omaggio"]?.ToObject<bool>() ?? false,
                                        ScontoPercentuale = offerta["scontoX100"]?.ToString(),
                                        ScontoEuro = offerta["scontoValore"]?.ToString()
                                    };
                                }

                                nuoveAttività.Add(attività);
                            }

                            // Inizializzazione o aggiunta alla lista esistente
                            if (page == 0)
                            {
                                Studente.AttivitàList = nuoveAttività;
                            }
                            else
                            {
                                if (Studente.AttivitàList == null)
                                    Studente.AttivitàList = new ObservableCollection<AttivitàM>();

                                foreach (var att in nuoveAttività)
                                {
                                    Studente.AttivitàList.Add(att);
                                }
                            }

                            objRisposta.Risultato = nuoveAttività;
                        }

                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadAttivitàStud", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> GetDetailAttivitàStud()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetDetailAttivitàStud", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/info-insegna/{Studente.SelectedAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempActivity = JsonConvert.DeserializeObject<AttivitàM>(objRisposta.Text);

                            if (tempActivity != null)
                            {
                                var jsonResponse = JObject.Parse(objRisposta.Text);

                                var offerteListJson = jsonResponse["escomInsegnaOfferte"] as JArray;
                                if (offerteListJson != null)
                                {
                                    tempActivity.OfferteWoSList = new ObservableCollection<OffertaM>();
                                    tempActivity.OfferteWSList = new ObservableCollection<OffertaM>();

                                    foreach (var offertaJson in offerteListJson)
                                    {
                                        var offerta = new OffertaM
                                        {
                                            IdOfferta = (string?)offertaJson["id"],
                                            Titolo = (string?)offertaJson["titolo"],
                                            Descrizione = (string?)offertaJson["descrizione"],
                                            DataInizio = (DateTime?)offertaJson["dataInizio"],
                                            DataFine = (DateTime?)offertaJson["dataScadenza"],
                                            IsOmaggio = (bool)offertaJson["omaggio"],
                                            ScontoEuro = (string?)offertaJson["scontoValore"],
                                            ScontoPercentuale = (string?)offertaJson["scontoX100"],
                                        };

                                        if (offerta.DataFine == null)
                                        {
                                            tempActivity.OfferteWoSList.Add(offerta);
                                        }
                                        else
                                        {
                                            tempActivity.OfferteWSList.Add(offerta);
                                        }
                                    }
                                }

                                Studente.SelectedAttività = tempActivity;
                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("GetDetailAttivitàStud", "1.0", "Errore nella deserializzazione dell'attività.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("GetDetailAttivitàStud", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> GetFotoAttivitàStud()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetFotoAttivitàStud", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/foto-insegna/{Studente.SelectedAttività.IdInsegna}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            AttivitàM tempActivity = new AttivitàM();

                            if (tempActivity != null)
                            {
                                var fotoListJson = JArray.Parse(objRisposta.Text);
                                if (fotoListJson != null)
                                {
                                    tempActivity.FotoList = new ObservableCollection<MediaM>();

                                    foreach (var fotoJson in fotoListJson)
                                    {
                                        var media = new MediaM
                                        {
                                            IsLogo = (bool)fotoJson["isLogo"],
                                            ImageFile = Base64Converter.ConvertBase64ToImageSource((string?)fotoJson["immagine"])
                                        };

                                        if (media.IsLogo)
                                        {
                                            tempActivity.Logo = media;
                                        }
                                        else
                                        {
                                            tempActivity.FotoList.Add(media);
                                        }
                                    }
                                }

                                if (tempActivity.Logo == null)
                                {
                                    tempActivity.Logo = new MediaM
                                    {
                                        IsLogo = true,
                                        ImageFile = ImageSource.FromFile("nologo_image.png")
                                    };
                                }

                                if (tempActivity.FotoList == null || tempActivity.FotoList.Count == 0)
                                {
                                    tempActivity.FotoList = new ObservableCollection<MediaM>
                                    {
                                        new MediaM
                                        {
                                            IsLogo = false,
                                            ImageFile = ImageSource.FromFile("nologo_image.png")
                                        }
                                    };
                                }

                                Studente.SelectedAttività.Logo = tempActivity.Logo;
                                Studente.SelectedAttività.FotoList = tempActivity.FotoList;
                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("GetFotoAttivitàStud", "1.0", "Errore nella deserializzazione dell'attività.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("GetFotoAttivitàStud", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> ChangeLikeStatusAttività(bool newStatus)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ChangeStatusAttività", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        idAnagrafica = Studente.IdStudente,
                        idEscomInsegna = Studente.SelectedAttività.IdInsegna,
                        stato = newStatus
                    };

                    string url = $"{Constants.BaseUrl}/api/studente/aggiungi-preferenza";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ChangeStatusAttività", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region StudentEventi
        public async Task<Risposta> LoadEventoStud(int page = 0, int size = 20, string chiave = "")
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadEventoStud", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/lista-eventi-enti?page={page}&size={size}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var jsonResponse = JObject.Parse(objRisposta.Text);
                            var contentArray = jsonResponse["content"]?.ToString();

                            // Deserializza i nuovi elementi
                            var nuoviEventi = JsonConvert.DeserializeObject<ObservableCollection<EventoM>>(contentArray);
                            objRisposta.Risultato = nuoviEventi;

                            // Se prima pagina, inizializza la lista (se necessario)
                            if (page == 0)
                            {
                                if (nuoviEventi != null && nuoviEventi.Count > 0)
                                {
                                    foreach (var evento in nuoviEventi)
                                    {
                                        if (!string.IsNullOrEmpty(evento.ImmagineBase64))
                                        {
                                            evento.Foto = new MediaM
                                            {
                                                Base64String = evento.ImmagineBase64,
                                                ImageFile = Base64Converter.ConvertBase64ToImageSource(evento.ImmagineBase64)
                                            };
                                        }
                                        else
                                        {
                                            evento.Foto = new MediaM
                                            {
                                                ImageFile = ImageSource.FromFile("nologo_image.png")
                                            };
                                        }

                                        if (evento.DataFine == null)
                                        {
                                            evento.Orario = new TimeSpan(evento.Data.Hour, evento.Data.Minute, 0);
                                            evento.Data = evento.Data.Date;

                                            evento.DateEventoTxt = evento.Data.ToString("dd/MM/yy") + " - " + evento.Orario.Value.ToString(@"hh\:mm");

                                            if (int.TryParse(evento.TotalSeats, out var total) && total > 0 && int.TryParse(evento.BookedSeats, out var booked) && booked >= 0)
                                            {
                                                if (booked >= total)
                                                {
                                                    evento.SeatsStatus = "Sold Out";
                                                    evento.SeatsStatusColor = "Red";
                                                }
                                                else
                                                {
                                                    var remaining = total - booked;

                                                    if (remaining <= 10)
                                                    {
                                                        evento.SeatsStatus = "Posti Limitati";
                                                        evento.SeatsStatusColor = "Orange";
                                                    }
                                                    else
                                                    {
                                                        evento.SeatsStatus = "Posti Limitati";
                                                        evento.SeatsStatusColor = "Green";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                evento.SeatsStatus = "Ingresso Libero";
                                                evento.SeatsStatusColor = "Green";
                                            }
                                        }
                                        else
                                        {
                                            evento.Orario = null;

                                            var startDisplay = DateTime.Today > evento.Data.Date ? DateTime.Today : evento.Data.Date;
                                            evento.DateEventoTxt = $"{startDisplay:dd/MM/yy} - {evento.DataFine.Value.Date:dd/MM/yy}";

                                            if (int.TryParse(evento.TotalSeats, out var total) && total > 0)
                                            {
                                                evento.SeatsStatus = "Posti Limitati";
                                                evento.SeatsStatusColor = "Green";
                                            }
                                            else
                                            {
                                                evento.SeatsStatus = "Ingresso Libero";
                                                evento.SeatsStatusColor = "Green";
                                            }
                                        }
                                    }

                                    Studente.EventsList = nuoviEventi;
                                }
                                else
                                {
                                    Studente.EventsList = new ObservableCollection<EventoM>();
                                }
                            }
                            else if (nuoviEventi != null && nuoviEventi.Count > 0)
                            {
                                if (Studente.EventsList == null)
                                    Studente.EventsList = new ObservableCollection<EventoM>();

                                foreach (var evento in nuoviEventi)
                                {
                                    if (!string.IsNullOrEmpty(evento.ImmagineBase64))
                                    {
                                        evento.Foto = new MediaM
                                        {
                                            Base64String = evento.ImmagineBase64,
                                            ImageFile = Base64Converter.ConvertBase64ToImageSource(evento.ImmagineBase64)
                                        };
                                    }
                                    else
                                    {
                                        evento.Foto = new MediaM
                                        {
                                            ImageFile = ImageSource.FromFile("nologo_image.png")
                                        };
                                    }

                                    if (evento.DataFine == null)
                                    {
                                        evento.Orario = new TimeSpan(evento.Data.Hour, evento.Data.Minute, 0);
                                        evento.Data = evento.Data.Date;

                                        evento.DateEventoTxt = evento.Data.ToString("dd/MM/yy") + " - " + evento.Orario.Value.ToString(@"hh\:mm");

                                        if (int.TryParse(evento.TotalSeats, out var total) && total > 0 && int.TryParse(evento.BookedSeats, out var booked) && booked >= 0)
                                        {
                                            if (booked >= total)
                                            {
                                                evento.SeatsStatus = "Sold Out";
                                                evento.SeatsStatusColor = "Red";
                                            }
                                            else
                                            {
                                                var remaining = total - booked;

                                                if (remaining <= 10)
                                                {
                                                    evento.SeatsStatus = "Posti Limitati";
                                                    evento.SeatsStatusColor = "Orange";
                                                }
                                                else
                                                {
                                                    evento.SeatsStatus = "Posti Limitati";
                                                    evento.SeatsStatusColor = "Green";
                                                }
                                            }
                                        }
                                        else
                                        {
                                            evento.SeatsStatus = "Ingresso Libero";
                                            evento.SeatsStatusColor = "Green";
                                        }
                                    }
                                    else
                                    {
                                        evento.Orario = null;

                                        var startDisplay = DateTime.Today > evento.Data.Date ? DateTime.Today : evento.Data.Date;
                                        evento.DateEventoTxt = $"{startDisplay:dd/MM/yy} - {evento.DataFine.Value.Date:dd/MM/yy}";

                                        if (int.TryParse(evento.TotalSeats, out var total) && total > 0 && int.TryParse(evento.BookedSeats, out var booked) && booked >= 0)
                                        {
                                            evento.SeatsStatus = "Posti Limitati";
                                            evento.SeatsStatusColor = "Green";
                                        }
                                        else
                                        {
                                            evento.SeatsStatus = "Ingresso Libero";
                                            evento.SeatsStatusColor = "Green";
                                        }
                                    }

                                    Studente.EventsList.Add(evento);
                                }
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadEventoStud", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> LoadDetailEventoStud()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadDetailEventoStud", "1.1", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/info-evento/{Studente.SelectedEvento.IdEvento}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);

                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var evento = JsonConvert.DeserializeObject<EventoM>(objRisposta.Text);

                            if (!string.IsNullOrEmpty(evento.ImmagineBase64))
                            {
                                evento.Foto = new MediaM
                                {
                                    Base64String = evento.ImmagineBase64,
                                    ImageFile = Base64Converter.ConvertBase64ToImageSource(evento.ImmagineBase64)
                                };
                            }
                            else
                            {
                                evento.Foto = new MediaM
                                {
                                    ImageFile = ImageSource.FromFile("nologo_image.png")
                                };
                            }

                            if (evento.DataFine == null)
                            {
                                evento.Orario = new TimeSpan(evento.Data.Hour, evento.Data.Minute, 0);
                                evento.Data = evento.Data.Date;
                            }
                            else
                            {
                                evento.Orario = null;
                            }

                            Studente.SelectedEvento = evento;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadDetailEventoStud", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> PrenotaEvento()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("PrenotaEvento", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/prenota-evento/{Studente.SelectedEvento.IdEvento}?dataPrenotazione={Studente.SelectedEvento.DataPrenotazione}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, null);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito) Studente.SelectedEvento.IsBooked = true;
                        else if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "400")
                        {
                            objRisposta.Errore.Messaggio = "Evento al completo: non è più possibile effettuare la prenotazione.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("PrenotaEvento", "", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> CancellaPrenotazione()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("CancellaPrenotazione", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/cancella-prenotazione/{Studente.SelectedEvento.IdEvento}?dataPrenotazione={Studente.SelectedEvento.DataPrenotazione}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.DeleteAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito) Studente.SelectedEvento.IsBooked = false;
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("CancellaPrenotazione", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region StudentQrCode
        public async Task<Risposta> GetTokenJWT()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GetTokenJWT", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/genera-qr";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var json = JObject.Parse(objRisposta.Text);
                            Studente.TokenJWT = json["token"]?.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("GetDetailAttivitàStud", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region StudentMaps
        public async Task<Risposta> LoadAttivitàFromPosition(string latitude, string longitude, double radius)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadAttivitàFromPosition", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {

                    if (!double.TryParse(latitude.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double lat))
                        throw new ArgumentException("Latitudine non valida");

                    if (!double.TryParse(longitude.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double lng))
                        throw new ArgumentException("Longitudine non valida");

                    string url = $"{Constants.BaseUrl}/api/studente/elabora-posizione" +
                                 $"?latitudine={lat.ToString(CultureInfo.InvariantCulture)}" +
                                 $"&longitudine={lng.ToString(CultureInfo.InvariantCulture)}" +
                                 $"&raggio={radius.ToString(CultureInfo.InvariantCulture)}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempAttivitàList = JsonConvert.DeserializeObject<ObservableCollection<AttivitàM>>(objRisposta.Text);

                            if (tempAttivitàList != null)
                            {
                                foreach (var attività in tempAttivitàList)
                                {
                                    if (!string.IsNullOrEmpty(attività.ImmagineBase64))
                                    {
                                        attività.Logo = new MediaM
                                        {
                                            Base64String = attività.ImmagineBase64,
                                            ImageFile = Base64Converter.ConvertBase64ToImageSource(attività.ImmagineBase64)
                                        };
                                    }
                                    else
                                    {
                                        attività.Logo = new MediaM
                                        {
                                            ImageFile = ImageSource.FromFile("nologo_image.png")
                                        };
                                    }
                                }

                                Studente.AttivitàList = tempAttivitàList;
                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("LoadAttivitàFromPosition", "1.0", "Errore nella deserializzazione delle attività.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadAttivitàFromPosition", "", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> LoadEventiFromPosition(string latitude, string longitude, double radius)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadEventoFromPosition", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {

                    if (!double.TryParse(latitude.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double lat))
                        throw new ArgumentException("Latitudine non valida");

                    if (!double.TryParse(longitude.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double lng))
                        throw new ArgumentException("Longitudine non valida");

                    string url = $"{Constants.BaseUrl}/api/studente/elabora-posizione-eventi" +
                                 $"?longitudine={lng.ToString(CultureInfo.InvariantCulture)}" +
                                 $"&latitudine={lat.ToString(CultureInfo.InvariantCulture)}" +
                                 $"&raggio={radius.ToString(CultureInfo.InvariantCulture)}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempEventiList = JsonConvert.DeserializeObject<ObservableCollection<EventoM>>(objRisposta.Text);

                            if (tempEventiList != null)
                            {
                                //foreach (var evento in tempEventiList)
                                //{
                                //    if (!string.IsNullOrEmpty(evento.ImmagineBase64))
                                //    {
                                //        evento.Foto = new MediaM
                                //        {
                                //            Base64String = evento.ImmagineBase64,
                                //            ImageFile = Base64Converter.ConvertBase64ToImageSource(evento.ImmagineBase64)
                                //        };
                                //    }
                                //    else
                                //    {
                                //        evento.Foto = new MediaM
                                //        {
                                //            ImageFile = ImageSource.FromFile("nologo_image.png")
                                //        };
                                //    }
                                //}

                                Studente.EventsList = tempEventiList;
                            }
                            else
                            {
                                objRisposta.Esito = false;
                                objRisposta.Errore = new Errore("LoadEventoFromPosition", "", "Errore nella deserializzazione degli eventi.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadEventoFromPosition", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #region StudentProfile
        public async Task<Risposta> LoadCorsiDiStudio()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/studenti/lista-corsi-universitari";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        Studente.CorsiDiLaureaList = JsonConvert.DeserializeObject<ObservableCollection<CorsoDiLaureaM>>(objRisposta.Text);
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadCategories", "1.0", ex.Message);

                return objRisposta;
            }
        }

        public async Task<Risposta> LoadPreferenze()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }

                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadPreferenze", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    string url = $"{Constants.BaseUrl}/api/studente/categorie-preferite-utente";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        HttpResponseMessage response = await client.GetAsync(url);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            var tempList = JsonConvert.DeserializeObject<ObservableCollection<CategorieM>>(objRisposta.Text);
                            Studente.PreferenzeList = new ObservableCollection<CategorieM>(tempList.Where(x => x.IdCategoria != 0));
                        }
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("LoadPreferenze", "", ex.Message);

                }

                return objRisposta;
            }

        }

        public async Task<Risposta> ChangePreferenzaStatus(CategorieM preferenza)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ChangePreferenzaStatus", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        idAnagrafica = Studente.IdStudente,
                        idCategoria = preferenza.IdCategoria,
                        idPreferenza = preferenza.IdPreferenza
                    };

                    string url = $"{Constants.BaseUrl}/api/studente/modifica-preferenze";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                        if (objRisposta.Esito)
                        {
                            objRisposta.Risultato = JsonConvert.DeserializeObject<CategorieM>(objRisposta.Text);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ChangePreferenzaStatus", "1.0", ex.Message);
                }

                return objRisposta;
            }
        }

        public async Task<Risposta> ModifyStudente()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await ExecuteRequest();

                if (!objRisposta.Esito && objRisposta.Errore != null && objRisposta.Errore.Numero == "403")
                {
                    Risposta refreshResponse = await RefreshToken(Utente.RefreshToken);

                    if (refreshResponse.Esito)
                    {
                        objRisposta = await ExecuteRequest();
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore.Numero = "401";
                    }
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ModifyStudente", "", ex.Message);
                return objRisposta;
            }

            async Task<Risposta> ExecuteRequest()
            {
                Risposta objRisposta = new Risposta();

                try
                {
                    var requestBody = new
                    {
                        idCorsoUniversitario = Studente.CorsoDiLaurea.IdCorso,
                        altro = Studente.AltroCorsoDiLaurea,
                        dataNascita = Studente.DataDiNascita,
                        password = string.IsNullOrEmpty(Studente.Password) ? null : Studente.Password,
                        telefono = Studente.Telefono,
                        indirizzo = Studente.Indirizzo,
                        privacy = Studente.Privacy
                    };

                    string url = $"{Constants.BaseUrl}/api/studente/modifica-anagrafica/{Studente.IdStudente}";

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utente.AuthToken);

                        // Serializzazione del body della richiesta in formato JSON
                        string jsonBody = JsonConvert.SerializeObject(requestBody);
                        HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        // Invio della richiesta POST
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        objRisposta = await HttpResponseHandler.HandleResponseAsync(response);
                    }
                }
                catch (Exception ex)
                {
                    // Gestione delle eccezioni
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("ModifyStudente", "", ex.Message);
                }

                return objRisposta;
            }
        }

        #endregion

        #endregion

    }
}
