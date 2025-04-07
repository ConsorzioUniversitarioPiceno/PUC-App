using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Ente.EnteMainMenu;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentMainMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.SharedViewModels
{
    public partial class SplashScreenVM : ObservableObject
    {

        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private UtenteM _utente;

        public SplashScreenVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Utente = new UtenteM();
        }
        public async Task Init_App()
        {
            Utente.TipoAccount = await SecureStorage.GetAsync("pucTipoAccount");
            Utente.AuthToken = await SecureStorage.GetAsync("pucToken");
            Utente.RefreshToken = await SecureStorage.GetAsync("pucRefreshToken");

            await Task.Delay(1500).ContinueWith(t =>
            {
                MainThread.InvokeOnMainThreadAsync(async () =>
                {

                    if (string.IsNullOrEmpty(Utente.AuthToken) || string.IsNullOrEmpty(Utente.RefreshToken) || string.IsNullOrEmpty(Utente.TipoAccount))
                    {
                        await navigation.NavigateToPage<LoginPage>();
                    }
                    else
                    {
                        Risposta objRisposta = new Risposta();
                        try
                        {

                            switch (Utente.TipoAccount)
                            {
                                case "Esercente":
                                    objRisposta = await dataPool.InitAppEsercente(Utente);
                                    await navigation.NavigateToPage<SellerHomePage>();
                                    break;

                                case "Ente":
                                    objRisposta = await dataPool.InitAppEnte(Utente);
                                    await navigation.NavigateToPage<EnteHomePage>();
                                    break;

                                case "Studente":
                                    objRisposta = await dataPool.InitAppStudente(Utente);
                                    await navigation.NavigateToPage<StudentHomePage>();
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            objRisposta.Esito = false;
                            await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SplashScreenViewModel - 1.0: {ex.Message}");
                        }
                    }

                });
            });

        }
    }
}
