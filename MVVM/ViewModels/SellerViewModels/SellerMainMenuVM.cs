using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;

namespace PUC.MVVM.ViewModels.SellerViewModels
{
    public partial class SellerMainMenuVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private ContentView _currentPage;

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private AttivitàM _attività;

        [ObservableProperty]
        private OffertaM _offerta;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _isQrCodeDetecting = true;

        [ObservableProperty]
        private bool _isQrCodeProcessing = false;

        [ObservableProperty]
        double _ringProgress = 0;


        #region IconColor

        [ObservableProperty]
        private string _homeIconColor;

        [ObservableProperty]
        private string _offerteIconColor;

        [ObservableProperty]
        private string _notificheIconColor;

        [ObservableProperty]
        private string _statisticheIconColor;

        [ObservableProperty]
        private string _offertaDateColor = "#1A2A48";

        [ObservableProperty]
        private string _percentageBgColor = "#D3D3D3";

        [ObservableProperty]
        private string _euroBgColor = "#D3D3D3";

        #endregion

        #region OfferteProp

        [ObservableProperty]
        private string? _chiaveOfferta = string.Empty;
        [ObservableProperty]
        private string? _chiaveOffertaOld;
        [ObservableProperty]
        private bool _isFirstOfferta;
        [ObservableProperty]
        private int _currentOffertePage = 0;
        [ObservableProperty]
        private int _pageSizeOfferte = SettingsM.PageSizeOfferteList;
        [ObservableProperty]
        private bool _isOfferteLoading;
        [ObservableProperty]
        private bool _hasMoreOfferte = true;
        [ObservableProperty]
        private bool _zeroOfferteTrovate = true;

        #endregion

        #region NotificheProp

        [ObservableProperty]
        private string? _chiaveNotifica = string.Empty;
        [ObservableProperty]
        private string? _chiaveNotificaOld;
        [ObservableProperty]
        private int _currentNotifichePage = 0;
        [ObservableProperty]
        private int _pageSizeNotifiche = SettingsM.PageSizeOfferteList;
        [ObservableProperty]
        private bool _isNotificheLoading;
        [ObservableProperty]
        private bool _hasMoreNotifiche = true;

        #endregion

        #region Feedback

        [ObservableProperty]
        private double _rating = 0;

        public string Star0HalfColor => Rating >= 0.5 ? "#FFD700" : "#D3D3D3";
        public string Star1Color => Rating >= 1 ? "#FFD700" : "#D3D3D3";
        public string Star1HalfColor => Rating >= 1.5 ? "#FFD700" : "#D3D3D3";
        public string Star2Color => Rating >= 2 ? "#FFD700" : "#D3D3D3";
        public string Star2HalfColor => Rating >= 2.5 ? "#FFD700" : "#D3D3D3";
        public string Star3Color => Rating >= 3 ? "#FFD700" : "#D3D3D3";
        public string Star3HalfColor => Rating >= 3.5 ? "#FFD700" : "#D3D3D3";
        public string Star4Color => Rating >= 4 ? "#FFD700" : "#D3D3D3";
        public string Star4HalfColor => Rating >= 4.5 ? "#FFD700" : "#D3D3D3";
        public string Star5Color => Rating >= 5 ? "#FFD700" : "#D3D3D3";

        #endregion

        #region Statistiche


        [ObservableProperty]
        private DateTime? _dataInizioOld;

        [ObservableProperty]
        private DateTime? _dataFineOld;

        #endregion

        public SellerMainMenuVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Seller = dataPool.Seller;
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

        [RelayCommand]
        public async Task GoBack_ToMainMenu_(string pageName)
        {
            dataPool.Seller.MainMenuPage = pageName;
            await navigation.GoBack();
        }

        [RelayCommand]
        public async Task<Risposta> Navigate(string? pageName)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(pageName))
                {
                    pageName = dataPool.Seller.MainMenuPage;

                    if (string.IsNullOrWhiteSpace(pageName))
                    {
                        pageName = "SellerHome";
                    }
                }

                HomeIconColor = OfferteIconColor = NotificheIconColor = StatisticheIconColor = "#999999";

                switch (pageName)
                {
                    case "SellerHome":

                        HomeIconColor = "#1A2A48";
                        CurrentPage = navigation.GetPageAsync<SellerHomePage>();
                        await CheckAttivazione();

                        break;

                    case "SellerOfferte":

                        if (string.IsNullOrEmpty(Seller.SelectedAttività.Indirizzo))
                        {
                            await pucPopupService.ShowAlertAsync("Attenzione", "Per accedere alle offerte, compila prima i dati della tua attività nella sezione 'Gestione Attività'.");
                            return objRisposta;
                        }

                        Seller.SelectedAttività.NewOfferta = new OffertaM();
                        CurrentOffertePage = 0;
                        ChiaveOfferta = string.Empty;
                        ChiaveOffertaOld = null;
                        HasMoreOfferte = true;
                        Seller.SelectedAttività.OfferteList = new ObservableCollection<OffertaM>();

                        objRisposta = await LoadOfferte_();

                        if (!objRisposta.Esito)
                        {
                            throw new Exception(objRisposta.Errore.Messaggio);
                        }

                        OfferteIconColor = "#1A2A48";
                        CurrentPage = navigation.GetPageAsync<SellerOffertePage>();
                        break;

                    case "SellerQRCode":

                        CurrentPage = navigation.GetPageAsync<SellerQRCodePage>();
                        break;

                    case "SellerNotifiche":

                        Seller.SelectedAttività.NewNotifica = new NotificaM();
                        CurrentNotifichePage = 0;
                        ChiaveNotifica = string.Empty;
                        ChiaveNotificaOld = null;
                        HasMoreNotifiche = true;
                        Seller.SelectedAttività.NotificheList = new ObservableCollection<NotificaM>();

                        objRisposta = await LoadNotifiche_();

                        if (!objRisposta.Esito)
                        {
                            throw new Exception(objRisposta.Errore.Messaggio);
                        }

                        NotificheIconColor = "#1A2A48";
                        CurrentPage = navigation.GetPageAsync<SellerNotifichePage>();
                        break;

                    case "SellerStatistiche":

                        Seller.SelectedAttività.Statistics = new StatisticsM();

                        Seller.SelectedAttività.Statistics.DataInizio = DateTime.Today.AddDays(-30);
                        Seller.SelectedAttività.Statistics.DataFine = DateTime.Today.AddDays(-1);

                        DataInizioOld = null;
                        DataFineOld = null;

                        objRisposta = await LoadStats_();

                        if (!objRisposta.Esito)
                        {
                            throw new Exception(objRisposta.Errore.Messaggio);
                        }

                        StatisticheIconColor = "#1A2A48";
                        CurrentPage = navigation.GetPageAsync<SellerStatistichePage>();

                        break;
                }
            }
            catch (Exception ex)
            {

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - Navigate: {ex.Message}");
                }
            }
            finally { IsLoading = false; }
            return objRisposta;
        }

        public async Task<Risposta> CheckAttivazione()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await dataPool.CheckAttivazioneEsercente();

                if (objRisposta.Esito)
                {
                    Seller = dataPool.Seller;

                    if (Seller.NotificaScadenza)
                    {
                        await pucPopupService.ShowAlertAsync("Attenzione", $"Il tuo account è attivo ma non hai ancora confermato la registrazione sulla PEC. Hai ancora {Seller.GiorniScadenza} giorni per completare la procedura, altrimenti l'account sarà disattivato.");
                    }
                }
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - CheckAttivazione: {ex.Message}");
            }

            return objRisposta;
        }

        #region Homepage

        [RelayCommand] public async Task GoToProfile_() { await navigation.NavigateToPage<SellerProfilePage>(); }
        [RelayCommand] public async Task GoTo_ListaAttività_() { await navigation.NavigateToPage<SellerListaAttivitàPage>(); }
        [RelayCommand] public async Task GoTo_GestioneAttività_() { await navigation.NavigateToPage<SellerAttivitàPage>(); }

        #endregion

        #region Offerte

        [RelayCommand]
        public async Task ResetChiave_()
        {
            ChiaveOfferta = string.Empty;
            await LoadOfferte_();
        }

        [RelayCommand]
        public async Task<Risposta> LoadOfferte_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (ChiaveOffertaOld == null || ChiaveOfferta.Trim() != ChiaveOffertaOld.Trim())
                {
                    CurrentOffertePage = 0;
                    HasMoreOfferte = true;
                    ChiaveOffertaOld = ChiaveOfferta;
                    Seller.SelectedAttività.OfferteList = new ObservableCollection<OffertaM>();
                }

                if (IsOfferteLoading || !HasMoreOfferte) return new Risposta();

                IsOfferteLoading = true;

                if (string.IsNullOrEmpty(ChiaveOfferta))
                {
                    objRisposta = await dataPool.LoadOfferte(CurrentOffertePage, PageSizeOfferte, false, "", "dataScadenza");
                }
                else
                {
                    ChiaveOfferta = ChiaveOfferta.Trim();

                    if (ChiaveOfferta.Length < 4)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La chiave di ricerca deve contenere almeno 4 caratteri.");
                        return objRisposta;
                    }

                    objRisposta = await dataPool.LoadOfferte(CurrentOffertePage, PageSizeOfferte, true, ChiaveOfferta, "dataCreazione,desc");
                }

                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<OffertaM>;

                    if (loadedItems == null || loadedItems.Count < PageSizeOfferte)
                    {
                        HasMoreOfferte = false;
                    }
                    else
                    {
                        CurrentOffertePage++;
                    }

                    Seller.SelectedAttività.OfferteList = dataPool.Seller.SelectedAttività.OfferteList;

                    ZeroOfferteTrovate = Seller.SelectedAttività.OfferteList == null || !Seller.SelectedAttività.OfferteList.Any();
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - LoadOfferte_: {ex.Message}");
                }
            }

            finally
            {
                IsOfferteLoading = false;
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task GoTo_AddOfferta_() { await navigation.NavigateToPage<SellerAddOffertaPage>(); }

        public void InitilizeAddOfferta()
        {
            if (Seller.SelectedAttività.OfferteList == null || !Seller.SelectedAttività.OfferteList.Any())
            {
                IsFirstOfferta = true;
                OffertaDateColor = "#D3D3D3";

                Seller.SelectedAttività.NewOfferta.HasNoExpiration = true;
                Seller.SelectedAttività.NewOfferta.CanExpire = false;
            }
            else
            {
                IsFirstOfferta = false;
                OffertaDateColor = "#1A2A48";

                Seller.SelectedAttività.NewOfferta.HasNoExpiration = false;
                Seller.SelectedAttività.NewOfferta.CanExpire = true;

                Seller.SelectedAttività.NewOfferta.DataInizio = DateTime.Today;
                Seller.SelectedAttività.NewOfferta.DataFine = DateTime.Today.AddDays(SettingsM.DefaultDurationOfferte);
            }
        }

        [RelayCommand]
        public async Task SelectOfferta_(OffertaM selectedOfferta)
        {
            try
            {
                Seller.SelectedAttività.SelectedOfferta = selectedOfferta;
                dataPool.Seller.SelectedAttività.SelectedOfferta = selectedOfferta;

                await navigation.NavigateToPage<SellerOffertaDetailPage>();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - SelectOfferta: {ex.Message}");
            }
        }

        public void InitilizeModOfferta()
        {
            if (Seller.SelectedAttività.SelectedOfferta != null)
            {
                if (Seller.SelectedAttività.SelectedOfferta.DataInizio != null && Seller.SelectedAttività.SelectedOfferta.DataFine != null)
                {
                    OffertaDateColor = "#1A2A48";
                    Seller.SelectedAttività.SelectedOfferta.HasNoExpiration = false;
                    Seller.SelectedAttività.SelectedOfferta.CanExpire = true;

                }
                else
                {
                    OffertaDateColor = "#D3D3D3";
                    Seller.SelectedAttività.SelectedOfferta.HasNoExpiration = true;
                    Seller.SelectedAttività.SelectedOfferta.CanExpire = false;
                }

                if (!string.IsNullOrEmpty(Seller.SelectedAttività.SelectedOfferta.ScontoPercentuale))
                {
                    Seller.SelectedAttività.SelectedOfferta.IsPercentage = true;

                    PercentageBgColor = "#F9F9F9";
                    EuroBgColor = "#D3D3D3";
                }
                else if (!string.IsNullOrEmpty(Seller.SelectedAttività.SelectedOfferta.ScontoEuro))
                {
                    Seller.SelectedAttività.SelectedOfferta.IsEuro = true;

                    EuroBgColor = "#F9F9F9";
                    PercentageBgColor = "#D3D3D3";
                }
                else
                {
                    Seller.SelectedAttività.SelectedOfferta.IsOmaggio = true;

                    EuroBgColor = "#D3D3D3";
                    PercentageBgColor = "#D3D3D3";
                }
            }
        }

        [RelayCommand]
        public void HasExpiratonDate_()
        {
            if (!IsFirstOfferta)
            {
                Seller.SelectedAttività.NewOfferta.HasNoExpiration = !Seller.SelectedAttività.NewOfferta.HasNoExpiration;

                if (Seller.SelectedAttività.NewOfferta.HasNoExpiration)
                {
                    Seller.SelectedAttività.NewOfferta.CanExpire = false;
                    OffertaDateColor = "#D3D3D3";
                }
                else
                {
                    Seller.SelectedAttività.NewOfferta.CanExpire = true;
                    OffertaDateColor = "#1A2A48";
                }
            }
        }

        [RelayCommand]
        public void ChangeTipoOfferta_(string tipoOfferta)
        {
            switch (tipoOfferta)
            {
                case "PercentualeAdd":

                    Seller.SelectedAttività.NewOfferta.IsPercentage = true;
                    Seller.SelectedAttività.NewOfferta.IsEuro = false;
                    Seller.SelectedAttività.NewOfferta.IsOmaggio = false;

                    Seller.SelectedAttività.NewOfferta.ScontoEuro = null;

                    PercentageBgColor = "#F9F9F9";
                    EuroBgColor = "#D3D3D3";

                    break;

                case "EuroAdd":

                    Seller.SelectedAttività.NewOfferta.IsPercentage = false;
                    Seller.SelectedAttività.NewOfferta.IsEuro = true;
                    Seller.SelectedAttività.NewOfferta.IsOmaggio = false;

                    Seller.SelectedAttività.NewOfferta.ScontoPercentuale = null;

                    EuroBgColor = "#F9F9F9";
                    PercentageBgColor = "#D3D3D3";
                    break;

                case "OmaggioAdd":

                    Seller.SelectedAttività.NewOfferta.IsPercentage = false;
                    Seller.SelectedAttività.NewOfferta.IsEuro = false;
                    Seller.SelectedAttività.NewOfferta.IsOmaggio = true;

                    Seller.SelectedAttività.NewOfferta.ScontoEuro = null;
                    Seller.SelectedAttività.NewOfferta.ScontoPercentuale = null;

                    EuroBgColor = "#D3D3D3";
                    PercentageBgColor = "#D3D3D3";
                    break;

                case "PercentualeMod":

                    Seller.SelectedAttività.SelectedOfferta.IsPercentage = true;
                    Seller.SelectedAttività.SelectedOfferta.IsEuro = false;
                    Seller.SelectedAttività.SelectedOfferta.IsOmaggio = false;

                    Seller.SelectedAttività.SelectedOfferta.ScontoEuro = null;

                    PercentageBgColor = "#F9F9F9";
                    EuroBgColor = "#D3D3D3";

                    break;

                case "EuroMod":

                    Seller.SelectedAttività.SelectedOfferta.IsPercentage = false;
                    Seller.SelectedAttività.SelectedOfferta.IsEuro = true;
                    Seller.SelectedAttività.SelectedOfferta.IsOmaggio = false;

                    Seller.SelectedAttività.SelectedOfferta.ScontoPercentuale = null;

                    EuroBgColor = "#F9F9F9";
                    PercentageBgColor = "#D3D3D3";
                    break;

                case "OmaggioMod":

                    Seller.SelectedAttività.SelectedOfferta.IsPercentage = false;
                    Seller.SelectedAttività.SelectedOfferta.IsEuro = false;
                    Seller.SelectedAttività.SelectedOfferta.IsOmaggio = true;

                    Seller.SelectedAttività.SelectedOfferta.ScontoEuro = null;
                    Seller.SelectedAttività.SelectedOfferta.ScontoPercentuale = null;

                    EuroBgColor = "#D3D3D3";
                    PercentageBgColor = "#D3D3D3";
                    break;
            }
        }

        [RelayCommand]
        public void SendNotifica_()
        {
            Seller.SelectedAttività.NewOfferta.SendNotifica = !Seller.SelectedAttività.NewOfferta.SendNotifica;
        }

        [RelayCommand]
        public async Task<Risposta> AddOfferta_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;
                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewOfferta.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un nome per l'offerta");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewOfferta.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per l'offerta");
                    return objRisposta;
                }

                if (!Seller.SelectedAttività.NewOfferta.HasNoExpiration)
                {
                    if (Seller.SelectedAttività.NewOfferta.DataInizio == null)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci una data di inizio per l'offerta o contrassegnala come 'Nessuna scadenza'");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.NewOfferta.DataInizio < DateTime.Today)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di inizio non può essere precedente a oggi.");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.NewOfferta.DataInizio > DateTime.Today.AddDays(SettingsM.MaxAdvanceOfferte))
                    //else if (Seller.SelectedAttività.NewOfferta.DataInizio > DateTime.Today.AddDays(dataPool.Settings.MaxAdvanceOfferte))
                    //else if (Seller.SelectedAttività.NewOfferta.DataInizio > DateTime.Today.AddDays(15))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di inizio è troppo lontana");
                        return objRisposta;
                    }

                    if (Seller.SelectedAttività.NewOfferta.DataFine == null)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci una data di scadenza per l'offerta o contrassegnala come 'Nessuna scadenza'");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.NewOfferta.DataFine < Seller.SelectedAttività.NewOfferta.DataInizio)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di scadenza non può essere precedente a quella di inizio.");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.NewOfferta.DataFine > DateTime.Today.AddDays(SettingsM.MaxDurationOfferte))
                    //else if (Seller.SelectedAttività.NewOfferta.DataFine > DateTime.Today.AddDays(dataPool.Settings.MaxDurationOfferte))
                    //else if (Seller.SelectedAttività.NewOfferta.DataFine > DateTime.Today.AddDays(365))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di scadenza è troppo lontana");
                        return objRisposta;
                    }
                }

                if (!Seller.SelectedAttività.NewOfferta.IsPercentage && !Seller.SelectedAttività.NewOfferta.IsEuro && !Seller.SelectedAttività.NewOfferta.IsOmaggio)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Seleziona un tipo di offerta");
                    return objRisposta;
                }
                else if (Seller.SelectedAttività.NewOfferta.IsPercentage)
                {
                    if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewOfferta.ScontoPercentuale))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci un valore % o modifica il tipo di offerta");
                        return objRisposta;
                    }
                    else if (!System.Text.RegularExpressions.Regex.IsMatch(Seller.SelectedAttività.NewOfferta.ScontoPercentuale, @"^\d{1,2}$"))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Formato valore percentuale non valido.");
                        return objRisposta;
                    }
                    else if (int.Parse(Seller.SelectedAttività.NewOfferta.ScontoPercentuale) < 5)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Lo sconto percentuale non può essere inferiore a 5%");
                        return objRisposta;
                    }
                }
                else if (Seller.SelectedAttività.NewOfferta.IsEuro)
                {
                    if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewOfferta.ScontoEuro))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci un valore in Euro o modifica il tipo di offerta");
                        return objRisposta;
                    }
                    else
                    {
                        Seller.SelectedAttività.NewOfferta.ScontoEuro = Seller.SelectedAttività.NewOfferta.ScontoEuro.Replace(',', '.');

                        if (!System.Text.RegularExpressions.Regex.IsMatch(Seller.SelectedAttività.NewOfferta.ScontoEuro, @"^\d{1,3}([.]\d{1,2})?$"))
                        {
                            await pucPopupService.ShowAlertAsync("Errore", "Formato valore in euro non valido");
                            return objRisposta;
                        }
                        else if (double.Parse(Seller.SelectedAttività.NewOfferta.ScontoEuro) < 0.50)
                        {
                            await pucPopupService.ShowAlertAsync("Errore", "Lo sconto non può essere inferiore a 0.50 euro");
                            return objRisposta;
                        }
                    }
                }

                if (Seller.SelectedAttività.NewOfferta.HasNoExpiration)
                {
                    Seller.SelectedAttività.NewOfferta.DataInizio = null;
                    Seller.SelectedAttività.NewOfferta.DataFine = null;
                }


                dataPool.Seller.SelectedAttività.NewOfferta = Seller.SelectedAttività.NewOfferta;

                objRisposta = await dataPool.AddOfferta();

                if (objRisposta.Esito)
                {

                    dataPool.Seller.MainMenuPage = "SellerOfferte";
                    await navigation.NavigateToPage<SellerMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Offerta aggiunta con successo");
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {

                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - Add_Offerta: {ex.Message}");
                }
            }
            finally { IsLoading = false; }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> ModifyOfferta_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;
                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedOfferta.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un nome per l'offerta");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedOfferta.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per l'offerta");
                    return objRisposta;
                }

                if (!Seller.SelectedAttività.SelectedOfferta.HasNoExpiration)
                {
                    if (Seller.SelectedAttività.SelectedOfferta.DataInizio == null)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci una data di inizio per l'offerta o contrassegnala come 'Nessuna scadenza'");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.SelectedOfferta.DataInizio < DateTime.Today)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di inizio non può essere precedente a oggi.");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.SelectedOfferta.DataInizio > DateTime.Today.AddDays(SettingsM.MaxAdvanceOfferte))
                    //else if (Seller.SelectedAttività.SelectedOfferta.DataInizio > DateTime.Today.AddDays(dataPool.Settings.MaxAdvanceOfferte))
                    //else if (Seller.SelectedAttività.SelectedOfferta.DataInizio > DateTime.Today.AddDays(15))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di inizio è troppo lontana");
                        return objRisposta;
                    }

                    if (Seller.SelectedAttività.SelectedOfferta.DataFine == null)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci una data di scadenza per l'offerta o contrassegnala come 'Nessuna scadenza'");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.SelectedOfferta.DataFine < Seller.SelectedAttività.SelectedOfferta.DataInizio)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di scadenza non può essere precedente a quella di inizio.");
                        return objRisposta;
                    }
                    else if (Seller.SelectedAttività.SelectedOfferta.DataFine > DateTime.Today.AddDays(SettingsM.MaxDurationOfferte))
                    //else if (Seller.SelectedAttività.SelectedOfferta.DataFine > DateTime.Today.AddDays(dataPool.Settings.MaxDurationOfferte))
                    //else if (Seller.SelectedAttività.SelectedOfferta.DataFine > DateTime.Today.AddDays(365))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La data di scadenza è troppo lontana");
                        return objRisposta;
                    }
                }

                if (!Seller.SelectedAttività.SelectedOfferta.IsPercentage && !Seller.SelectedAttività.SelectedOfferta.IsEuro && !Seller.SelectedAttività.SelectedOfferta.IsOmaggio)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Seleziona un tipo di offerta");
                    return objRisposta;
                }
                else if (Seller.SelectedAttività.SelectedOfferta.IsPercentage)
                {
                    if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedOfferta.ScontoPercentuale))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci un valore % o modifica il tipo di offerta");
                        return objRisposta;
                    }
                    else if (!System.Text.RegularExpressions.Regex.IsMatch(Seller.SelectedAttività.SelectedOfferta.ScontoPercentuale, @"^\d{1,2}$"))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Formato valore percentuale non valido.");
                        return objRisposta;
                    }
                }
                else if (Seller.SelectedAttività.SelectedOfferta.IsEuro)
                {
                    if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedOfferta.ScontoEuro))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci un valore in Euro o modifica il tipo di offerta");
                        return objRisposta;
                    }
                    else
                    {
                        Seller.SelectedAttività.SelectedOfferta.ScontoEuro = Seller.SelectedAttività.SelectedOfferta.ScontoEuro.Replace(',', '.');

                        if (!System.Text.RegularExpressions.Regex.IsMatch(Seller.SelectedAttività.SelectedOfferta.ScontoEuro, @"^\d{1,3}([.]\d{1,2})?$"))
                        {
                            await pucPopupService.ShowAlertAsync("Errore", "Formato valore in euro non valido");
                            return objRisposta;
                        }
                    }
                }

                if (Seller.SelectedAttività.SelectedOfferta.HasNoExpiration)
                {
                    Seller.SelectedAttività.SelectedOfferta.DataInizio = null;
                    Seller.SelectedAttività.SelectedOfferta.DataFine = null;
                }


                dataPool.Seller.SelectedAttività.SelectedOfferta = Seller.SelectedAttività.SelectedOfferta;

                objRisposta = await dataPool.ModifyOfferta();

                if (objRisposta.Esito)
                {

                    dataPool.Seller.MainMenuPage = "SellerOfferte";
                    await navigation.NavigateToPage<SellerMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Offerta modificata con successo");

                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {

                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - Modify_Offerta: {ex.Message}");
                }
            }

            finally { IsLoading = false; }
            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> DeleteOfferta_(OffertaM deletableOfferta)
        {
            Risposta objRisposta = new Risposta();
            try
            {

                if (Seller.SelectedAttività.OfferteList.Count <= 1)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Non puoi eliminare l'offerta.");
                    return objRisposta;
                }

                // Mostra un alert per chiedere conferma
                bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Sei sicuro di voler procedere con l'eliminazione? L'operazione non è recuperabile.", "Sì", "No");

                if (!confirmDelete)
                {
                    return objRisposta;
                }

                objRisposta = await dataPool.DeleteOfferta(deletableOfferta);

                if (objRisposta.Esito)
                {
                    CurrentOffertePage = 0;
                    HasMoreOfferte = true;
                    ChiaveOfferta = string.Empty;
                    ChiaveOffertaOld = null;
                    Seller.SelectedAttività.OfferteList.Clear();

                    objRisposta = await LoadOfferte_();
                    if (!objRisposta.Esito)
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "500")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Questa offerta non può essere eliminata");
                    return objRisposta;
                }
                else if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - Delete_Offerta: {ex.Message}");
                }
            }
            return objRisposta;
        }

        #endregion

        #region QrCode

        public async Task<Risposta> VerificaQrCodeStudente(string scannedQrCode)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                if (IsQrCodeProcessing) return objRisposta;

                IsQrCodeProcessing = true;
                IsQrCodeDetecting = false;

                objRisposta = await dataPool.VerifyQrCodeSeller(scannedQrCode);

                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    if (objRisposta.Esito)
                    {
                        await pucPopupService.ShowAlertAsync("Successo", $"QrCode valido.");
                    }
                    else if (!objRisposta.Esito && objRisposta.Errore.Numero == "404")
                    {
                        await pucPopupService.ShowAlertAsync("Errore", $"QrCode già validato recentemente.");
                    }
                    else
                    {
                        await pucPopupService.ShowAlertAsync("Errore", $"QrCode non valido");
                    }

                    //await Navigate("SellerHome");

                    await Task.Delay(1000);
                    IsQrCodeDetecting = true;
                    IsQrCodeProcessing = false;
                });
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    if (objRisposta.Errore.Numero == "401")
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                        await navigation.NavigateToPage<LoginPage>();
                    }
                    else
                    {
                        await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - VerificaQrCodeStudente: {ex.Message}");

                        await Task.Delay(1000);
                        IsQrCodeDetecting = true;
                        IsQrCodeProcessing = false;
                    }
                });
            }

            return objRisposta;
        }

        #endregion

        #region Notifiche

        [RelayCommand]
        public async Task ResetChiaveNotifiche_()
        {
            ChiaveNotifica = string.Empty;
            await LoadNotifiche_();
        }

        [RelayCommand]
        public async Task<Risposta> LoadNotifiche_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (ChiaveNotificaOld == null || ChiaveNotifica.Trim() != ChiaveNotificaOld.Trim())
                {
                    CurrentNotifichePage = 0;
                    HasMoreNotifiche = true;
                    ChiaveNotificaOld = ChiaveNotifica;
                    Seller.SelectedAttività.NotificheList = new ObservableCollection<NotificaM>();
                }

                if (IsNotificheLoading || !HasMoreNotifiche) return new Risposta();

                IsNotificheLoading = true;

                if (string.IsNullOrEmpty(ChiaveNotifica))
                {
                    objRisposta = await dataPool.LoadNotifiche(CurrentNotifichePage, PageSizeNotifiche, "");
                }
                else
                {
                    ChiaveNotifica = ChiaveNotifica.Trim();

                    if (ChiaveNotifica.Length < 4)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La chiave di ricerca deve contenere almeno 4 caratteri.");
                        return objRisposta;
                    }

                    objRisposta = await dataPool.LoadNotifiche(CurrentNotifichePage, PageSizeNotifiche, ChiaveNotifica);
                }

                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<NotificaM>;

                    if (loadedItems == null || loadedItems.Count < PageSizeNotifiche)
                    {
                        HasMoreNotifiche = false;
                    }
                    else
                    {
                        CurrentNotifichePage++;
                    }

                    Seller.SelectedAttività.NotificheList = dataPool.Seller.SelectedAttività.NotificheList;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - LoadNotifiche_: {ex.Message}");
                }
            }
            finally
            {
                IsNotificheLoading = false;
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task GoTo_AddNotifica_() { await navigation.NavigateToPage<SellerAddNotificaPage>(); }

        public void InitilizeAddNotifica()
        {
            Seller.SelectedAttività.NewNotifica.DataInvio = DateTime.Today.AddDays(1);
            Seller.SelectedAttività.NewNotifica.OraInvio = new TimeSpan(12, 0, 0);
        }

        [RelayCommand]
        public async Task SelectNotifica_(NotificaM selectedNotifica)
        {
            try
            {
                dataPool.Seller.SelectedAttività.SelectedNotifica = Seller.SelectedAttività.SelectedNotifica = selectedNotifica;

                await navigation.NavigateToPage<SellerNotificaDetailPage>();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - SelectNotifica_: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task<Risposta> AddNotifica_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewNotifica.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un nome per la notifica");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewNotifica.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per la notifica");
                    return objRisposta;
                }

                DateTime data = Seller.SelectedAttività.NewNotifica.DataInvio.Date;
                TimeSpan ora = Seller.SelectedAttività.NewNotifica.OraInvio;

                DateTime dataInvio = data.Add(ora);

                if (dataInvio < DateTime.Now)
                {
                    await pucPopupService.ShowAlertAsync("Data/Ora non valida",
                        "La data e l’ora di invio non possono essere anteriori a questo momento");
                    return objRisposta;
                }

                if (!DateValidator.IsSendTimeAllowed(data, ora))
                {
                    await pucPopupService.ShowAlertAsync(
                        "Orario non valido",
                        "Le notifiche possono essere inviate solo nei seguenti intervalli:\n" +
                        "• Lun-Ven: 08:00-13:00 / 15:00-21:00\n" +
                        "• Sabato: 10:00-13:00 / 16:00-19:00\n" +
                        "• Domenica: non consentite");
                    return objRisposta;
                }

                dataPool.Seller.SelectedAttività.NewNotifica = Seller.SelectedAttività.NewNotifica;

                objRisposta = await dataPool.AddNotifica();

                if (objRisposta.Esito)
                {
                    dataPool.Seller.MainMenuPage = "SellerNotifiche";
                    await navigation.NavigateToPage<SellerMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Notifica aggiunta con successo");
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - AddNotifica: {ex.Message}");
                }
            }
            finally { IsLoading = false; }
            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> ModifyNotifica_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedNotifica.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un nome per la notifica");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedNotifica.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per la notifica");
                    return objRisposta;
                }

                DateTime data = Seller.SelectedAttività.SelectedNotifica.DataInvio.Date;
                TimeSpan ora = Seller.SelectedAttività.SelectedNotifica.OraInvio;

                DateTime dataInvio = data.Add(ora);

                if (dataInvio < DateTime.Now)
                {
                    await pucPopupService.ShowAlertAsync("Data/Ora non valida",
                        "La data e l’ora di invio non possono essere anteriori a questo momento");
                    return objRisposta;
                }

                if (!DateValidator.IsSendTimeAllowed(data, ora))
                {
                    await pucPopupService.ShowAlertAsync(
                        "Orario non valido",
                        "Le notifiche possono essere inviate solo nei seguenti intervalli:\n" +
                        "• Lun-Ven: 08:00-13:00 / 15:00-21:00\n" +
                        "• Sabato: 10:00-13:00 / 16:00-19:00\n" +
                        "• Domenica: non consentite");
                    return objRisposta;
                }

                dataPool.Seller.SelectedAttività.SelectedNotifica = Seller.SelectedAttività.SelectedNotifica;

                objRisposta = await dataPool.ModifyNotifica();

                if (objRisposta.Esito)
                {

                    dataPool.Seller.MainMenuPage = "SellerNotifiche";
                    await navigation.NavigateToPage<SellerMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Notifica modificata con successo");

                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - ModifyNotifica_: {ex.Message}");
                }
            }
            finally { IsLoading = false; }
            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> DeleteNotifica_(NotificaM deletableNotifica)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                //bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Sei sicuro di voler procedere con l'eliminazione? L'operazione non è recuperabile.", "Sì", "No");

                //if (!confirmDelete)
                //{
                //    return objRisposta;
                //}

                objRisposta = await dataPool.DeleteNotifica(deletableNotifica);

                if (objRisposta.Esito)
                {
                    Seller.SelectedAttività.NewNotifica = new NotificaM();
                    CurrentNotifichePage = 0;
                    ChiaveNotifica = string.Empty;
                    ChiaveNotificaOld = null;
                    HasMoreNotifiche = true;
                    Seller.SelectedAttività.NotificheList = new ObservableCollection<NotificaM>();

                    objRisposta = await LoadNotifiche_();

                    if (!objRisposta.Esito)
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - DeleteNotifica_ : {ex.Message}");
                }
            }
            return objRisposta;
        }

        #endregion

        #region Statistiche

        [RelayCommand]
        public async Task<Risposta> LoadStats_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                var dataInizio = Seller.SelectedAttività.Statistics.DataInizio;
                var dataFine = Seller.SelectedAttività.Statistics.DataFine;

                if (DataInizioOld == dataInizio && DataFineOld == dataFine)
                {
                    return objRisposta;
                }

                if (dataInizio > dataFine)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "La data di inizio non può essere successiva alla data di fine.");
                    objRisposta.Esito = false;
                    return objRisposta;
                }

                int maxGiorni = SettingsM.MaxIntervalloGiorni;
                double giorni = (dataFine.Date - dataInizio.Date).TotalDays;

                if (giorni > maxGiorni)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", $"L'intervallo non può superare {maxGiorni} giorni.");
                    objRisposta.Esito = false;
                    return objRisposta;
                }

                dataPool.Seller.SelectedAttività.Statistics = Seller.SelectedAttività.Statistics;

                objRisposta = await dataPool.LoadStatistics();

                if (!objRisposta.Esito)
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                Seller.SelectedAttività.Statistics = dataPool.Seller.SelectedAttività.Statistics;

                DataInizioOld = Seller.SelectedAttività.Statistics.DataInizio;
                DataFineOld = Seller.SelectedAttività.Statistics.DataFine;

                if (double.TryParse(Seller.SelectedAttività.Statistics.NumeroTransazioni, out var num) &&
                    double.TryParse(Seller.SelectedAttività.Statistics.NumeroTransazioniTot, out var tot) &&
                    tot > 0)
                {
                    Seller.SelectedAttività.Statistics.PercentualeTransazioni = num / tot;
                }

                await AnimateTo(Seller.SelectedAttività.Statistics.PercentualeTransazioni, 1200);

                SetRating(Seller.SelectedAttività.Statistics.MediaFeedBack);

            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SMMVM - LoadStat: {ex.Message}");
                }
            }

            return objRisposta;
        }
        public async Task AnimateTo(double target01, int durationMs = 1200)
        {
            await MainThread.InvokeOnMainThreadAsync(() => RingProgress = 0);

            target01 = Math.Clamp(target01, 0, 1);
            double start = RingProgress;
            var sw = Stopwatch.StartNew();

            while (sw.ElapsedMilliseconds < durationMs)
            {
                double t = sw.ElapsedMilliseconds / (double)durationMs;

                double v = start + (target01 - start) * t;

                // aggiorna sempre sul thread UI
                await Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(() => RingProgress = v);

                await Task.Delay(16); // ~60 FPS
            }

            await Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(() => RingProgress = target01);
        }

        private void SetRating(string rating)
        {
            if (double.TryParse(rating, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                Rating = result;
            }
        }

        partial void OnRatingChanged(double value)
        {
            OnPropertyChanged(nameof(Star0HalfColor));
            OnPropertyChanged(nameof(Star1Color));
            OnPropertyChanged(nameof(Star1HalfColor));
            OnPropertyChanged(nameof(Star2Color));
            OnPropertyChanged(nameof(Star2HalfColor));
            OnPropertyChanged(nameof(Star3Color));
            OnPropertyChanged(nameof(Star3HalfColor));
            OnPropertyChanged(nameof(Star4Color));
            OnPropertyChanged(nameof(Star4HalfColor));
            OnPropertyChanged(nameof(Star5Color));
        }

        #endregion
    }
}