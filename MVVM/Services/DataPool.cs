using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PUC.CustomResult;
using PUC.MVVM.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using PUC.MVVM.Utilities;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using Plugin.Firebase.CloudMessaging;

namespace PUC.MVVM.Services
{
    public partial class DataPool : ObservableObject, IDataPool
    {
        [ObservableProperty]
        private Uri _endpoint;

        [ObservableProperty]
        private UtenteM _utente;

        [ObservableProperty]
        private AttivitàM _attività;

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private EnteM _ente;

        [ObservableProperty]
        private StudenteM _studente;
        public DataPool()
        {
            Utente = new UtenteM();

            Seller = new SellerM
            {
                SelectedAttività = new AttivitàM
                {
                    Categorie = new ObservableCollection<CategorieM>(),
                    SelectedCategoria = new CategorieM()

                }
            }; 

            Attività = new AttivitàM();
            Ente = new EnteM();
            Studente = new StudenteM();
        }


        public async Task<Risposta> LoadCategories()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                string url = $"{Constants.BaseUrl}/api/esercenti/ListaCategoriaEsCom";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    objRisposta = await HttpResponseHandler.HandleResponseAsync(response);

                    if (objRisposta.Esito)
                    {
                        CategorieM categorie = JsonConvert.DeserializeObject<CategorieM>(objRisposta.Text);
                        Seller.SelectedAttività.Categorie = new ObservableCollection<CategorieM> { categorie };
                    }

                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("LoadCategories", "1.2", ex.Message);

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

                        if (Seller.SelectedAttività.SelectedCategoria.NomeCategoria != null)
                        {
                            Seller.SelectedAttività.SelectedCategoria.NomeCategoria = string.Empty;
                        }

                        if (Seller.SelectedAttività.NomeInsegna != null)
                        {
                            Seller.SelectedAttività.NomeInsegna = string.Empty;
                        }

                        if (Seller.Promoter != null)
                        {
                            Seller.Promoter = string.Empty;
                        }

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

        public async Task<Risposta> ConfermaDati(SellerM seller)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                var requestBody = new
                {
                    username = seller.Username,
                    hashPassword = seller.Password,
                    partitaIva = seller.PartitaIva,
                    ragSociale = seller.RagioneSociale,
                    indirizzo = seller.Indirizzo,
                    citta = seller.Città,
                    provincia = seller.Provincia,
                    cap = seller.Cap,
                    promoter = string.IsNullOrEmpty(seller.Promoter) ? null : seller.Promoter,
                    insegna = string.IsNullOrEmpty(seller.SelectedAttività.NomeInsegna) ? null : seller.SelectedAttività.NomeInsegna,
                    categoria = new { nomeCategoria = seller.SelectedAttività.SelectedCategoria.NomeCategoria }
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

                    objRisposta =  await HttpResponseHandler.HandleResponseAsync(response);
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

        public async Task<Risposta> Login(UtenteM utente)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                var requestBody = new
                {
                    username = utente.Username,
                    hashPassword = utente.Password,
                    tokenFMC = utente.TokenFMC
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

        public async Task<Risposta> InitAppEsercente(UtenteM utente)
        {
            Risposta objRisposta = new Risposta();

            try
            {


                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AutoLogin", "1.1", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> InitAppEnte(UtenteM utente)
        {
            Risposta objRisposta = new Risposta();

            try
            {


                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AutoLogin", "1.1", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> InitAppStudente(UtenteM utente)
        {
            Risposta objRisposta = new Risposta();

            try
            {


                return objRisposta;
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("AutoLogin", "1.1", ex.Message);
                return objRisposta;
            }
        }

        public async Task<Risposta> RefreshToken(UtenteM utente)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                //var requestBody = new
                //{
                //    refreshToken = utente.RefreshToken
                //};
                //string url = $"{Constants.BaseUrl}/api/auth/refresh";
                //using (HttpClient client = new HttpClient())
                //{
                //    // Serializzazione del body della richiesta in formato JSON
                //    string jsonBody = JsonConvert.SerializeObject(requestBody);
                //    HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                //    // Invio della richiesta POST
                //    HttpResponseMessage response = await client.PostAsync(url, content);
                //    if (response.IsSuccessStatusCode)
                //    {
                //        // Se la risposta è positiva, impostiamo Esito a true
                //        objRisposta.Esito = true;
                //    }
                //    else
                //    {
                //        // In caso di errore, impostiamo Esito a false e memorizziamo l'errore
                //        objRisposta.Esito = false;
                //        objRisposta.Errore = new Errore("RefreshToken", "1.0", "Errore durante il refresh del token.");
                //    }
                //}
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
    }
}
