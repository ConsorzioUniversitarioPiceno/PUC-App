using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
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
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private ContentView _currentPage;

        public SellerMainMenuVM(INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            InitializeCurrentPageAsync();
        }

        private async Task InitializeCurrentPageAsync()
        {
            Risposta objRisposta = new Risposta();
            try
            {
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
                        CurrentPage = await navigation.GetPageAsync<SellerHomePage>();
                        break;
                    case "SellerOfferte":
                        CurrentPage = await navigation.GetPageAsync<SellerOffertePage>();
                        break;
                    case "SellerQRCode":
                        CurrentPage = await navigation.GetPageAsync<SellerQRCodePage>();
                        break;
                    case "SellerStatistiche":
                        CurrentPage = await navigation.GetPageAsync<SellerNotifichePage>();
                        break;
                    case "SellerProfile":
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
    }
}
