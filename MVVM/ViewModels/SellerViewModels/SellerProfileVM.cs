using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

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
        private UtenteM _utente;

        [ObservableProperty]
        private bool _isPwdVisible;

        [ObservableProperty]
        private string _pwdButtonTxt = "Modifica Password";

        [ObservableProperty]
        private string _pwd1;

        [ObservableProperty]
        private string _pwd2;

        public SellerProfileVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;

            Seller = dataPool.Seller;
            Utente = dataPool.Utente;
        }

        [RelayCommand] public async Task GoBack_() 
        {
            dataPool.Seller.MainMenuPage = "SellerHome";
            await navigation.GoBack(); 
        }

        [RelayCommand]
        public void ShowPwd_()
        {
            IsPwdVisible = !IsPwdVisible;

            if (IsPwdVisible)
            {
                PwdButtonTxt = "Annulla Modifica";

                Pwd1 = string.Empty;
                Pwd2 = string.Empty;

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
                objRisposta = await dataPool.LoadSeller();

                if (objRisposta.Esito)
                {
                    Seller = dataPool.Seller;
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

        [RelayCommand]
        public async Task<Risposta> Modify_Profile_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (IsPwdVisible)
                {
                    if (string.IsNullOrWhiteSpace(Pwd1))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Password");
                        return objRisposta;
                    }

                    string password = Pwd1.Trim();
                    string confirmPassword = Pwd2.Trim();

                    // Verifica se la password soddisfa i criteri di sicurezza
                    string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#\$%\^&\*])(?=.{8,})";

                    if (!Regex.IsMatch(password, pattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La password deve contenere almeno 8 caratteri, inclusi una lettera maiuscola, una minuscola, un numero e un carattere speciale.");
                        return objRisposta;
                    }

                    // Verifica se le password corrispondono
                    if (password != confirmPassword)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Le password non corrispondono.");
                        return objRisposta;
                    }

                    dataPool.Seller.Password = password;

                }

                dataPool.Seller.Città = Seller.Città;
                dataPool.Seller.Indirizzo = Seller.Indirizzo;
                dataPool.Seller.Provincia = Seller.Provincia;
                dataPool.Seller.Cap = Seller.Cap;

                objRisposta = await dataPool.ModifySeller();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Profilo aggiornato con successo");

                    objRisposta = await dataPool.LoadAttività();
                    if (!objRisposta.Esito)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    }

                    dataPool.Seller.MainMenuPage = "SellerHome";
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
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - 1.0: {ex.Message}");
            }

            return objRisposta;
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

                    await SecureStorage.SetAsync("pucTipoAccount", string.Empty);
                    await SecureStorage.SetAsync("pucAuthToken", string.Empty);
                    await SecureStorage.SetAsync("pucRefreshToken", string.Empty);
                    await SecureStorage.SetAsync("pucFCMToken", string.Empty);
                    await SecureStorage.SetAsync("pucUsername", string.Empty);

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

        [RelayCommand]
        public async Task<Risposta> Delete_Account_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.DeleteAccount();

                if (objRisposta.Esito)
                {

                    await SecureStorage.SetAsync("pucTipoAccount", string.Empty);
                    await SecureStorage.SetAsync("pucAuthToken", string.Empty);
                    await SecureStorage.SetAsync("pucRefreshToken", string.Empty);
                    await SecureStorage.SetAsync("pucFCMToken", string.Empty);
                    await SecureStorage.SetAsync("pucUsername", string.Empty);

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
