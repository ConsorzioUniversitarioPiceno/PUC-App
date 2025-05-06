using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;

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

        public SellerMainMenuVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Seller = dataPool.Seller;
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

        #region MainMenu
        public async Task InitializeMainMenu()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                HomeIconColor = "#1A2A48";
                OfferteIconColor = "#999999";
                NotificheIconColor = "#999999";
                StatisticheIconColor = "#999999";

                CurrentPage = await navigation.GetPageAsync<SellerHomePage>();
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - 1.0: {ex.Message}");
                await navigation.NavigateToPage<LoginPage>();
                return;
            }

        }

        [RelayCommand]
        private async Task Navigate(string pageName)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                switch (pageName)
                {
                    case "SellerHome":

                        HomeIconColor = "#1A2A48";
                        OfferteIconColor = "#999999";
                        NotificheIconColor = "#999999";
                        StatisticheIconColor = "#999999";

                        CurrentPage = await navigation.GetPageAsync<SellerHomePage>();
                        break;

                    case "SellerOfferte":

                        HomeIconColor = "#999999";
                        OfferteIconColor = "#1A2A48";
                        NotificheIconColor = "#999999";
                        StatisticheIconColor = "#999999";

                        CurrentPage = await navigation.GetPageAsync<SellerOffertePage>();
                        break;

                    case "SellerQRCode":

                        HomeIconColor = "#999999";
                        OfferteIconColor = "#999999";
                        NotificheIconColor = "#999999";
                        StatisticheIconColor = "#999999";

                        CurrentPage = await navigation.GetPageAsync<SellerQRCodePage>();
                        break;

                    case "SellerNotifiche":

                        HomeIconColor = "#999999";
                        OfferteIconColor = "#999999";
                        NotificheIconColor = "#1A2A48";
                        StatisticheIconColor = "#999999";

                        CurrentPage = await navigation.GetPageAsync<SellerNotifichePage>();
                        break;

                    case "SellerStatistiche":

                        HomeIconColor = "#999999";
                        OfferteIconColor = "#999999";
                        NotificheIconColor = "#999999";
                        StatisticheIconColor = "#1A2A48";

                        CurrentPage = await navigation.GetPageAsync<SellerStatistichePage>();
                        break;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - 2.0: {ex.Message}");
                return;
            }

        }

        #endregion

        #region Homepage

        [RelayCommand] public async Task GoTo_Profile_() { await navigation.NavigateToPage<SellerProfilePage>(); }
        [RelayCommand] public async Task GoTo_ListaAttività_() { await navigation.NavigateToPage<SellerListaAttivitàPage>(); }
        [RelayCommand] public async Task GoTo_GestioneAttività_() { await navigation.NavigateToPage<SellerAttivitàPage>(); }

        #endregion

        #region OffertePages

        public async Task<Risposta> Load_Offerte()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.LoadOfferte();

                if (objRisposta.Esito)
                {
                    Seller.SelectedAttività.OfferteList = dataPool.Seller.SelectedAttività.OfferteList;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    objRisposta.Esito = false;
                    await navigation.NavigateToPage<LoginPage>();
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - Load_Offerte: {ex.Message}");

                return objRisposta;
            }
        }

        [RelayCommand] 
        public async Task GoTo_AddOfferta_() 
        { 
            Seller.SelectedAttività.NewOfferta = new OffertaM();
            Seller.SelectedAttività.NewOfferta.HasNoExpiration = false;
            Seller.SelectedAttività.NewOfferta.CanExpire = true;
            Seller.SelectedAttività.NewOfferta.DataInizio = DateTime.Today;
            Seller.SelectedAttività.NewOfferta.DataFine = DateTime.Today.AddDays(30);

            await navigation.NavigateToPage<SellerAddOffertaPage>(); 
        }

        [RelayCommand]
        public void HasExpiratonDate_()
        {
            Seller.SelectedAttività.NewOfferta.HasNoExpiration = !Seller.SelectedAttività.NewOfferta.HasNoExpiration;

            if(Seller.SelectedAttività.NewOfferta.HasNoExpiration == true)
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

        [RelayCommand]
        public void ChangeTipoOfferta_(string tipoOfferta)
        {
            switch (tipoOfferta)
            {
                case "Percentuale":

                    Seller.SelectedAttività.NewOfferta.IsPercentage = true;
                    Seller.SelectedAttività.NewOfferta.IsEuro = false;
                    Seller.SelectedAttività.NewOfferta.IsOmaggio = false;

                    Seller.SelectedAttività.NewOfferta.ScontoEuro = null;

                    PercentageBgColor = "#F9F9F9";
                    EuroBgColor = "#D3D3D3";

                    break;

                case "Euro":

                    Seller.SelectedAttività.NewOfferta.IsPercentage = false;
                    Seller.SelectedAttività.NewOfferta.IsEuro = true;
                    Seller.SelectedAttività.NewOfferta.IsOmaggio = false;

                    Seller.SelectedAttività.NewOfferta.ScontoPercentuale = null;

                    EuroBgColor = "#F9F9F9";
                    PercentageBgColor = "#D3D3D3";
                    break;

                case "Omaggio":

                    Seller.SelectedAttività.NewOfferta.IsPercentage = false;
                    Seller.SelectedAttività.NewOfferta.IsEuro = false;
                    Seller.SelectedAttività.NewOfferta.IsOmaggio = true;

                    Seller.SelectedAttività.NewOfferta.ScontoEuro = null;
                    Seller.SelectedAttività.NewOfferta.ScontoPercentuale = null;

                    EuroBgColor = "#D3D3D3";
                    PercentageBgColor = "#D3D3D3";
                    break;
            }
        }

        [RelayCommand]
        public async Task Select_Offerta_(OffertaM selectedOfferta)
        {
            try
            { 
                Seller.SelectedAttività.SelectedOfferta = selectedOfferta;
                dataPool.Seller.SelectedAttività.SelectedOfferta = selectedOfferta;

                await navigation.NavigateToPage<SellerOffertaDetailPage>();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - Select_Offerta: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task<Risposta> Add_Offerta_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewOfferta.Titolo ))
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
                    else if (Seller.SelectedAttività.NewOfferta.DataFine == null)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci una data di scadenza per l'offerta o contrassegnala come 'Nessuna scadenza'");
                        return objRisposta;
                    }
                }

                if(!Seller.SelectedAttività.NewOfferta.IsPercentage && !Seller.SelectedAttività.NewOfferta.IsEuro && !Seller.SelectedAttività.NewOfferta.IsOmaggio)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Seleziona un tipo di offerta");
                    return objRisposta;
                }
                else if(Seller.SelectedAttività.NewOfferta.IsPercentage && string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewOfferta.ScontoPercentuale))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un valore % o modifica il tipo di offerta");
                    return objRisposta;
                }
                else if (Seller.SelectedAttività.NewOfferta.IsEuro)
                {
                    if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NewOfferta.ScontoEuro))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci un valore in Euro o modifica il tipo di offerta");
                        return objRisposta;
                    }
                    else if (!System.Text.RegularExpressions.Regex.IsMatch(Seller.SelectedAttività.NewOfferta.ScontoEuro, @"^[0-9]{1,4}(,[0-9]{1,2})?$"))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Formato valore in euro non valido");
                        return objRisposta;
                    }
                }

                dataPool.Seller.SelectedAttività.NewOfferta = Seller.SelectedAttività.NewOfferta;

                objRisposta = await dataPool.AddOfferta();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Offerta aggiunta con successo");

                    objRisposta = await dataPool.LoadOfferte();
                    if (!objRisposta.Esito)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    }

                    await navigation.NavigateToPage<SellerMainMenuPage>();

                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    return objRisposta;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - Add_Offerta: {ex.Message}");
            }

            return objRisposta;
        }

        #endregion
    }
}