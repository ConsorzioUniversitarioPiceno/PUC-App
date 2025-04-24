using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using System.Collections.ObjectModel;

namespace PUC.MVVM.ViewModels.SellerViewModels
{
    public partial class SellerProfileVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private bool _isPwdVisible;

        [ObservableProperty]
        private string _pwdButtonTxt = "Modifica Password";

        public SellerProfileVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;

            Seller = dataPool.Seller;
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

        [RelayCommand]
        public void ShowPwd_()
        {
            IsPwdVisible = !IsPwdVisible;

            if (IsPwdVisible)
            {
                PwdButtonTxt = "Annulla Modifica";
            }
            else
            {
                PwdButtonTxt = "Modifica Password";
            }
        }

        public async Task<Risposta> Load_Seller()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                //objRisposta = await dataPool.LoadSeller();

                //if (objRisposta.Esito)
                //{
                //    Seller = dataPool.Seller;
                //}
                //else
                //{
                //    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                //    objRisposta.Esito = false;
                //    await navigation.GoBack();
                //}

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - 2.0: {ex.Message}");

                return objRisposta;
            }
        }

        [RelayCommand]
        public async Task<Risposta> Logout_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.Logout();

                if (objRisposta.Esito)
                {
                    dataPool.Seller = new();
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    objRisposta.Esito = false;
                    await navigation.GoBack();
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - 2.0: {ex.Message}");

                return objRisposta;
            }
        }
    }
}
// manca l'endpoit per ricevere le info
// testare il logout