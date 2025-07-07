using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Ente.EnteMainMenu;
using PUC.MVVM.Views.SharedView;
using System.Collections.ObjectModel;
using System.Linq.Expressions;

namespace PUC.MVVM.ViewModels.EnteViewModels
{
    public partial class EnteMainMenuVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private ContentView _currentPage;

        [ObservableProperty]
        private EnteM _ente;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _isQrCodeDetecting = true;

        [ObservableProperty]
        private bool _isQrCodeProcessing = false;


        #region IconColor

        [ObservableProperty]
        private string _homeIconColor;

        [ObservableProperty]
        private string _offerteIconColor;

        [ObservableProperty]
        private string _notificheIconColor;

        [ObservableProperty]
        private string _statisticheIconColor;

        #endregion

        #region EventiProp

        [ObservableProperty]
        private string? _chiaveEvento = string.Empty;
        [ObservableProperty]
        private string? _chiaveEventoOld;
        [ObservableProperty]
        private int _currentEventiPage = 0;
        [ObservableProperty]
        private int _pageSize = SettingsM.PageSizeOfferteList;
        [ObservableProperty]
        private bool _isEventiLoading;
        [ObservableProperty]
        private bool _hasMoreItems = true;

        #endregion

        public EnteMainMenuVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Ente = dataPool.Ente;
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

        [RelayCommand]
        public async Task GoBack_ToMainMenu_(string pageName)
        {
            dataPool.Ente.MainMenuPage = pageName;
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
                    pageName = dataPool.Ente.MainMenuPage;

                    if (string.IsNullOrWhiteSpace(pageName))
                    {
                        pageName = "SellerHome";
                    }
                }

                HomeIconColor = OfferteIconColor = NotificheIconColor = StatisticheIconColor = "#999999";

                switch (pageName)
                {
                    case "EnteHome":

                        HomeIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteHomePage>();

                        break;

                    case "EnteEventi":


                        OfferteIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteEventiPage>();
                        break;

                    case "EnteQRCode":

                        CurrentPage = navigation.GetPageAsync<EnteQRCodePage>();
                        break;

                    case "EnteNotifiche":

                        NotificheIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteNotifichePage>();
                        break;

                    case "EnteStatistiche":

                        StatisticheIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteStatistichePage>();
                        break;
                }

                IsLoading = false;

            }
            catch (Exception ex)
            {
                IsLoading = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - Navigate: {ex.Message}");
                }
            }
            return objRisposta;
        }
    }
}
