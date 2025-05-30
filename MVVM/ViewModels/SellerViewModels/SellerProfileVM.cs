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
        private bool _isSpinnerActive;

        #region PWD

        [ObservableProperty]
        private bool _isPwdVisible;

        [ObservableProperty]
        private string _pwdButtonTxt = "Modifica Password";

        [ObservableProperty]
        private string _pwd1;

        [ObservableProperty]
        private bool _pwdEye1;

        [ObservableProperty]
        private bool _pwdEyeSlash1 = true;

        [ObservableProperty]
        private bool _isPwd1Hidden = true;

        [ObservableProperty]
        private string _pwd2;

        [ObservableProperty]
        private bool _pwdEye2;

        [ObservableProperty]
        private bool _pwdEyeSlash2 = true;

        [ObservableProperty]
        private bool _isPwd2Hidden = true;

        #endregion

        public SellerProfileVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;

            Seller = dataPool.Seller;
            Utente = dataPool.Utente;
        }

        [RelayCommand]
        public async Task GoBack_()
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
                IsPwd1Hidden = true;
                PwdEyeSlash1 = true;
                PwdEye1 = false;

                Pwd2 = string.Empty;
                IsPwd2Hidden = true;
                PwdEyeSlash2 = true;
                PwdEye2 = false;

            }
            else
            {
                PwdButtonTxt = "Modifica Password";
            }
        }

        [RelayCommand]
        public void ShowPwd1()
        {
            IsPwd1Hidden = !IsPwd1Hidden;

            if (IsPwd1Hidden)
            {
                PwdEyeSlash1 = true;
                PwdEye1 = false;
            }
            else
            {
                PwdEyeSlash1 = false;
                PwdEye1 = true;
            }
        }

        [RelayCommand]
        public void ShowPwd2()
        {
            IsPwd2Hidden = !IsPwd2Hidden;

            if (IsPwd2Hidden)
            {
                PwdEyeSlash2 = true;
                PwdEye2 = false;
            }
            else
            {
                PwdEyeSlash2 = false;
                PwdEye2 = true;
            }
        }

        public async Task<Risposta> Load_Seller()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsSpinnerActive = true;
                await navigation.NavigateToModalPage(new SellerSpinnerPage());

                objRisposta = await dataPool.LoadSeller();

                if (objRisposta.Esito)
                {
                    Seller = dataPool.Seller;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                await navigation.GoBackFromModal();

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - LoadSeller: {ex.Message}");
                    await GoBack_();
                }
            }

            await navigation.GoBackFromModal();
            IsSpinnerActive = false;

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> Modify_Profile_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsSpinnerActive = true;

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

                if (string.IsNullOrWhiteSpace(Seller.Indirizzo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci l'indirizzo");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.Città))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Città");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.Provincia))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Provincia");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.Cap))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il CAP della tua città");
                    return objRisposta;
                }

                await navigation.NavigateToModalPage(new SellerSpinnerPage());

                dataPool.Seller.Città = Seller.Città;
                dataPool.Seller.Indirizzo = Seller.Indirizzo;
                dataPool.Seller.Provincia = Seller.Provincia;
                dataPool.Seller.Cap = Seller.Cap;

                objRisposta = await dataPool.ModifySeller();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Profilo aggiornato con successo");

                    dataPool.Seller.MainMenuPage = "SellerHome";

                    await navigation.GoBackFromModal();

                    await navigation.NavigateToPage<SellerMainMenuPage>();
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                await navigation.GoBackFromModal();

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM -ModifyProfile: {ex.Message}");
                }
            }

            IsSpinnerActive = false;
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
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - Logout: {ex.Message}");
                }
                return objRisposta;
            }
        }

        [RelayCommand]
        public async Task<Risposta> Delete_Account_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Sei sicuro di voler procedere con l'eliminazione dell'account? L'operazione non è recuperabile.", "Sì", "No");

                if (!confirmDelete)
                {
                    return objRisposta;
                }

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
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - DeleteAccount: {ex.Message}");
                }
                return objRisposta;
            }
        }
    }
}
