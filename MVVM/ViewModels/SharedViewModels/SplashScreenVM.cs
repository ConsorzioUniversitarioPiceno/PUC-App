using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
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

        [ObservableProperty]
        private string _versione = Constants.AppVersion;

        public SplashScreenVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Utente = new UtenteM();
        }
        public async Task Init_App()
        {
            Utente.TipoAccount = await SecureStorage.GetAsync("pucTipoAccount") ?? string.Empty;
            Utente.AuthToken = await SecureStorage.GetAsync("pucAuthToken") ?? string.Empty;
            Utente.RefreshToken = await SecureStorage.GetAsync("pucRefreshToken") ?? string.Empty;
            Utente.TokenFMC = await SecureStorage.GetAsync("pucFCMToken") ?? string.Empty;
            Utente.Username = await SecureStorage.GetAsync("pucUsername") ?? string.Empty;

            await Task.Delay(2000).ContinueWith(t =>
            {
                MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await SettingsM.GetSettings();

                    if (string.IsNullOrEmpty(Utente.AuthToken) || string.IsNullOrEmpty(Utente.RefreshToken) || string.IsNullOrEmpty(Utente.TipoAccount) || string.IsNullOrEmpty(Utente.TokenFMC) || string.IsNullOrEmpty(Utente.Username))
                    {
                        await navigation.NavigateToPage<LoginPage>();
                    }
                    else
                    {
                        Risposta objRisposta = new Risposta();
                        try
                        {
                            dataPool.Utente = Utente;
                            switch (Utente.TipoAccount)
                            {
                                case "ESERCENTE":

                                    objRisposta = await dataPool.LoadAttività();

                                    if (objRisposta.Esito)
                                    {
                                        dataPool.Seller.MainMenuPage = "SellerHome";
                                        await navigation.NavigateToPage<SellerMainMenuPage>();
                                    }
                                    else
                                    {
                                        await pucPopupService.ShowAlertAsync("Attenzione", "Sessione scaduta");

                                        await SecureStorage.SetAsync("pucTipoAccount", string.Empty);
                                        await SecureStorage.SetAsync("pucAuthToken", string.Empty);
                                        await SecureStorage.SetAsync("pucRefreshToken", string.Empty);
                                        await SecureStorage.SetAsync("pucFCMToken", string.Empty);
                                        await SecureStorage.SetAsync("pucUsername", string.Empty);

                                        await navigation.NavigateToPage<LoginPage>();
                                    }
                                    break;

                                case "ENTE":

                                    objRisposta = await dataPool.LoadEnte();

                                    if (objRisposta.Esito)
                                    {
                                        dataPool.Ente.MainMenuPage = "EnteHome";
                                        await navigation.NavigateToPage<EnteMainMenuPage>();
                                    }
                                    else
                                    {
                                        await pucPopupService.ShowAlertAsync("Attenzione", "Sessione scaduta");

                                        await SecureStorage.SetAsync("pucTipoAccount", string.Empty);
                                        await SecureStorage.SetAsync("pucAuthToken", string.Empty);
                                        await SecureStorage.SetAsync("pucRefreshToken", string.Empty);
                                        await SecureStorage.SetAsync("pucFCMToken", string.Empty);
                                        await SecureStorage.SetAsync("pucUsername", string.Empty);

                                        await navigation.NavigateToPage<LoginPage>();
                                    }

                                    break;

                                case "STUDENTE":

                                    objRisposta = await dataPool.LoadStudente();

                                    if (objRisposta.Esito)
                                    {
                                        if ()
                                        {
                                            switch (tipo.ToLowerInvariant())
                                            {
                                                case "feedback":

                                                    break;

                                                case "offerta":

                                                    break;

                                                case "evento":

                                                    break;

                                                default:
                                                    // altro tipo: non navighiamo (apre solo l’app)
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            dataPool.Studente.MainMenuPage = "StudentHome";
                                            await navigation.NavigateToPage<StudentMainMenuPage>();
                                        }
                                    }
                                    else
                                    {
                                        await pucPopupService.ShowAlertAsync("Attenzione", "Sessione scaduta");

                                        await SecureStorage.SetAsync("pucTipoAccount", string.Empty);
                                        await SecureStorage.SetAsync("pucAuthToken", string.Empty);
                                        await SecureStorage.SetAsync("pucRefreshToken", string.Empty);
                                        await SecureStorage.SetAsync("pucFCMToken", string.Empty);
                                        await SecureStorage.SetAsync("pucUsername", string.Empty);

                                        await navigation.NavigateToPage<LoginPage>();
                                    }
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            objRisposta.Esito = false;
                            await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SplashScreenVM - InitApp: {ex.Message}");
                        }
                    }

                });
            });

        }
    }
}
