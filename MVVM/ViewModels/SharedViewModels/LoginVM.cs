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

        public LoginVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Utente = new UtenteM();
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

                Utente.Password = PasswordHasher.HashPassword(Utente.Password);
                Utente.TokenFMC = await TokenGenerator.GenerateToken();

                objRisposta = await dataPool.Login(Utente);

                if (objRisposta.Esito)
                {
                    await SecureStorage.SetAsync("pucTipoAccount", Utente.TipoAccount);
                    await SecureStorage.SetAsync("pucToken", Utente.AuthToken);
                    await SecureStorage.SetAsync("pucRefreshToken", Utente.RefreshToken);

                    switch (Utente.TipoAccount)
                    {
                        case "Esercente":
                            await navigation.NavigateToPage<SellerAppShell>();
                            break;

                        case "Ente":
                            await navigation.NavigateToPage<EnteAppShell>();
                            break;

                        case "Studente":
                            await navigation.NavigateToPage<StudentAppShell>();
                            break;
                    }
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Credenziali non valide");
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
