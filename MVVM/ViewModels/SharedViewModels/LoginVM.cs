using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;
using PUC.CustomResult;
using PUC.MVVM.AppShells;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Services.ReCaptcha;
using PUC.MVVM.Utilities;
using PUC.MVVM.ViewModels.EnteViewModels;
using PUC.MVVM.ViewModels.SellerViewModels;
using PUC.MVVM.ViewModels.StudentViewModels;
using PUC.MVVM.Views.Ente.EnteAccess;
using PUC.MVVM.Views.Ente.EnteMainMenu;
using PUC.MVVM.Views.Seller.SellerAccess;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentAccess;
using PUC.MVVM.Views.Student.StudentMainMenu;

namespace PUC.MVVM.ViewModels.SharedViewModels
{
    public partial class LoginVM : ObservableObject
    {

        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private UtenteM _utente;

        [ObservableProperty]
        private bool _isPwdHidden = true;

        [ObservableProperty]
        private bool _pwdEye;

        [ObservableProperty]
        private bool _pwdEyeSlash = true;

        public LoginVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Utente = new UtenteM();
        }

        [RelayCommand]
        public void ShowPwd() 
        { 
            IsPwdHidden = !IsPwdHidden;

            if (IsPwdHidden)
            {
                PwdEyeSlash = true;
                PwdEye = false;
            }
            else
            {
                PwdEyeSlash = false;
                PwdEye = true;
            }
        }

        [RelayCommand]
        private async Task Login_()
        {
            Risposta objRisposta = new Risposta();
            try
            {

                if (string.IsNullOrWhiteSpace(Utente.Username) || string.IsNullOrWhiteSpace(Utente.Password))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire username e password");
                    return;
                }

                IsPwdHidden = true;

                Utente.TokenFMC = await TokenGenerator.GenerateToken();

                await SecureStorage.SetAsync("pucFCMToken", Utente.TokenFMC);
                await SecureStorage.SetAsync("pucUsername", Utente.Username);

                objRisposta = await dataPool.Login(Utente);

                if (objRisposta.Esito)
                {

                    Utente = dataPool.Utente;

                    switch (Utente.TipoAccount)
                    {
                        case "ESERCENTE":

                            objRisposta = await dataPool.LoadAttività();

                            if (objRisposta.Esito)
                            {
                                await navigation.NavigateToPage<SellerMainMenuPage>();
                            }
                            else
                            {
                                Utente.Password = string.Empty;
                                await pucPopupService.ShowAlertAsync("Attenzione", objRisposta.Errore.Messaggio);
                                return;
                            }

                            break;

                        case "ENTE":
                            await navigation.NavigateToPage<EnteAppShell>();
                            break;

                        case "STUDENTE":
                            await navigation.NavigateToPage<StudentAppShell>();
                            break;
                    }
                }
                else
                {
                    Utente.Password = string.Empty;
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    return;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore LoginViewModel - 1.0: {ex.Message}");
                return;
            }
        }

        [RelayCommand]
        private async Task Crea_Account()
        {
            await navigation.NavigateToPage<UserRoleSelectionPage>();
        }

        [RelayCommand]
        private async Task Sono_Un_Esercente()
        {
            await navigation.NavigateToPage<SellerRegistrationPage>();
        }

        [RelayCommand]
        private async Task Sono_Un_Ente()
        {
            await navigation.NavigateToPage<EnteRegistrationPage>();
        }

        [RelayCommand]
        private async Task Sono_Uno_Studente()
        {
            await navigation.NavigateToPage<StudentRegistrationPage>();
        }
    }
}
