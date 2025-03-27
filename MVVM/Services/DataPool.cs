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

            //Seller = new SellerM();
            //Seller.SelectedAttività = new AttivitàM();
            //Seller.SelectedAttività.Categorie = new ObservableCollection<CategorieM>();

            Seller = new SellerM
            {
                SelectedAttività = new AttivitàM
                {
                    Categorie = new ObservableCollection<CategorieM>()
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
                string url = $"{Constants.BaseUrl}/api/esercenti/ListaCategorieEsCom";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();

                        if (!string.IsNullOrEmpty(responseBody))
                        {
                            // Deserializza il JSON in una lista di oggetti CategorieM
                            Seller.SelectedAttività.Categorie = JsonConvert.DeserializeObject<ObservableCollection<CategorieM>>(responseBody);
                            objRisposta.Esito = true;
                        }
                        else
                        {
                            objRisposta.Esito = false;
                            objRisposta.Errore = new Errore("LoadCategories", "1.0", objRisposta.Errore.Messaggio);
                        }
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore = new Errore("LoadCategories", "1.1", objRisposta.Errore.Messaggio);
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

            if (string.IsNullOrEmpty(partitaIva))
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("SignIn - Cerca P.IVA", "SignIn-1.0", "Inserisci una Partita IVA valida.");

                return objRisposta;
            }

            try
            {
                string url = $"{Constants.BaseUrl}/api/esercenti/VerificaPartitaIva?partitaIva={partitaIva}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();

                        if (responseBody != null && responseBody.Length > 0)
                        {

                            var tempSeller = JsonConvert.DeserializeObject<SellerM>(responseBody);

                            if (tempSeller != null)
                            {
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
                                objRisposta.Errore = new Errore("CercaEsercente by P.IVA", "1.0", objRisposta.Errore.Messaggio);
                            }
                        }

                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore = new Errore("CercaEsercente by P.IVA", "1.1", objRisposta.Errore.Messaggio);
                    }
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
                // Creazione dell'oggetto da inviare nel body della richiesta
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

                    if (response.IsSuccessStatusCode)
                    {
                        // Se la risposta è positiva, impostiamo Esito a true
                        objRisposta.Esito = true;
                    }
                    else
                    {
                        // In caso di errore, impostiamo Esito a false e memorizziamo l'errore
                        objRisposta.Esito = false;
                        objRisposta.Errore = new Errore("ConfermaDati", "1.0", "Errore durante la conferma dei dati.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Gestione delle eccezioni
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("ConfermaDati", "1.1", ex.Message);
            }

            return objRisposta;
        }
        public Task<Risposta> Login(UtenteM utente)
        {
            throw new NotImplementedException();
        }

    }
}
