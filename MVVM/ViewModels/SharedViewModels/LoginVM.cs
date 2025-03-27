using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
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

            if (string.IsNullOrWhiteSpace(Utente.Username) || string.IsNullOrWhiteSpace(Utente.Password))
            {
                await pucPopupService.ShowAlertAsync("Attenzione", "Inserire username e password");
                return;
            }

            try
            {
                objRisposta = await dataPool.Login(Utente);

                if (!objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Credenziali non valide");
                    return;
                }
                else
                {
                    await SecureStorage.SetAsync("username", Utente.Username);
                    await SecureStorage.SetAsync("password", Utente.Password);
                    await SecureStorage.SetAsync("TipoAccount", Utente.TipoAccount);

                    switch (Utente.TipoAccount)
                    {
                        case "Esercente":
                            await navigation.NavigateToPage<SellerHomePage>();
                            break;

                        case "Ente":
                            await navigation.NavigateToPage<EnteHomePage>();
                            break;

                        case "Studente":
                            await navigation.NavigateToPage<StudentHomePage>();
                            break;
                    }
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
