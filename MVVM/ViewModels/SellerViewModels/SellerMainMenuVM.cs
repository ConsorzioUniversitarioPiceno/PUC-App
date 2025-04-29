using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        #region IconColor

        [ObservableProperty]
        private string _homeIconColor;

        [ObservableProperty]
        private string _offerteIconColor;

        [ObservableProperty]
        private string _qrCodeIconColor;

        [ObservableProperty]
        private string _notificheIconColor;

        [ObservableProperty]
        private string _statisticheIconColor;

        #endregion

        public SellerMainMenuVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Seller = dataPool.Seller;
            Attività = dataPool.Attività;

        }

        #region MainMenu
        public async Task InitializeCurrentPageAsync()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                HomeIconColor = "#1A2A48";
                OfferteIconColor = "#AAAAAA";
                QrCodeIconColor = "#AAAAAA";
                NotificheIconColor = "#AAAAAA";
                StatisticheIconColor = "#AAAAAA";

                CurrentPage = await navigation.GetPageAsync<SellerHomePage>();
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - 1.0: {ex.Message}");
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
                        OfferteIconColor = "#AAAAAA";
                        QrCodeIconColor = "#AAAAAA";
                        NotificheIconColor = "#AAAAAA";
                        StatisticheIconColor = "#AAAAAA";

                        CurrentPage = await navigation.GetPageAsync<SellerHomePage>();
                        break;

                    case "SellerOfferte":

                        HomeIconColor = "#AAAAAA";
                        OfferteIconColor = "#1A2A48";
                        QrCodeIconColor = "#AAAAAA";
                        NotificheIconColor = "#AAAAAA";
                        StatisticheIconColor = "#AAAAAA";

                        CurrentPage = await navigation.GetPageAsync<SellerOffertePage>();
                        break;

                    case "SellerQRCode":

                        HomeIconColor = "#AAAAAA";
                        OfferteIconColor = "#AAAAAA";
                        QrCodeIconColor = "#1A2A48";
                        NotificheIconColor = "#AAAAAA";
                        StatisticheIconColor = "#AAAAAA";

                        CurrentPage = await navigation.GetPageAsync<SellerQRCodePage>();
                        break;

                    case "SellerNotifiche":

                        HomeIconColor = "#AAAAAA";
                        OfferteIconColor = "#AAAAAA";
                        QrCodeIconColor = "#AAAAAA";
                        NotificheIconColor = "#1A2A48";
                        StatisticheIconColor = "#AAAAAA";

                        CurrentPage = await navigation.GetPageAsync<SellerNotifichePage>();
                        break;

                    case "SellerStatistiche":

                        HomeIconColor = "#AAAAAA";
                        OfferteIconColor = "#AAAAAA";
                        QrCodeIconColor = "#AAAAAA";
                        NotificheIconColor = "#AAAAAA";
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

        [RelayCommand] public async Task GoTo_GestioneOfferte_() 
        {
            HomeIconColor = "#AAAAAA";
            OfferteIconColor = "#1A2A48";
            QrCodeIconColor = "#AAAAAA";
            NotificheIconColor = "#AAAAAA";
            StatisticheIconColor = "#AAAAAA";

            await navigation.GetPageAsync<SellerOffertePage>(); 
        }
        [RelayCommand] public async Task GoTo_GestioneNotifiche_() 
        {
            HomeIconColor = "#AAAAAA";
            OfferteIconColor = "#AAAAAA";
            QrCodeIconColor = "#AAAAAA";
            NotificheIconColor = "#1A2A48";
            StatisticheIconColor = "#AAAAAA";

            await navigation.GetPageAsync<SellerNotifichePage>(); 
        }
        [RelayCommand] public async Task GoTo_VisualizzaStatistiche_() 
        {
            HomeIconColor = "#AAAAAA";
            OfferteIconColor = "#AAAAAA";
            QrCodeIconColor = "#AAAAAA";
            NotificheIconColor = "#AAAAAA";
            StatisticheIconColor = "#1A2A48";

            await navigation.GetPageAsync<SellerStatistichePage>();
        }


        #endregion
    }
}
