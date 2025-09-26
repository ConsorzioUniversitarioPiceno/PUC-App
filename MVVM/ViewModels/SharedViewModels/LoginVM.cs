using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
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
        private bool _isLoading;

        [ObservableProperty]
        private bool _isPwdHidden = true;

        [ObservableProperty]
        private bool _pwdEye;

        [ObservableProperty]
        private bool _pwdEyeSlash = true;

        [ObservableProperty]
        private string _recoveryEmail;

        [ObservableProperty]
        private string _dichiarazioneAccessibilità;

        public LoginVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            cDataPool.ClearData();
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Utente = new UtenteM();
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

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
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(Utente.Username) || string.IsNullOrWhiteSpace(Utente.Password))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire username e password");
                    return;
                }

                IsPwdHidden = true;

                Utente.Password = Utente.Password.Trim();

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
                                dataPool.Seller.MainMenuPage = "SellerHome";
                                await navigation.NavigateToPage<SellerMainMenuPage>();
                            }
                            else
                            {
                                Utente.Password = string.Empty;
                                throw new Exception(objRisposta.Errore.Messaggio);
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
                                Utente.Password = string.Empty;
                                throw new Exception(objRisposta.Errore.Messaggio);
                            }

                            break;

                        case "STUDENTE":

                            objRisposta = await dataPool.LoadStudente();

                            if (objRisposta.Esito)
                            {
                                dataPool.Studente.MainMenuPage = "StudentHome";
                                await navigation.NavigateToPage<StudentMainMenuPage>();
                            }
                            else
                            {
                                Utente.Password = string.Empty;
                                throw new Exception(objRisposta.Errore.Messaggio);
                            }

                            break;
                    }
                }
                else
                {
                    Utente.Password = string.Empty;

                    IsPwdHidden = true;
                    PwdEyeSlash = true;
                    PwdEye = false;

                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"LoginVM - Login: {ex.Message}");
                return;
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task Show_RecuperaPWD_()
        {
            await navigation.ShowPopupAsync<RecuperoPasswordPopup>();
        }

        [RelayCommand]
        private async Task Send_RecoveryEmail_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (string.IsNullOrWhiteSpace(RecoveryEmail))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire l'email per il recupero della password");
                    return;
                }

                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!System.Text.RegularExpressions.Regex.IsMatch(RecoveryEmail, emailPattern))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire un indirizzo email valido");
                    return;
                }

                objRisposta = await dataPool.SendRecoveryEmail(RecoveryEmail);

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Ti è stata inviata un'email con le istruzioni da seguire");
                    RecoveryEmail = string.Empty;

                    await navigation.ClosePopupAsync();
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"LoginVM - Login: {ex.Message}");
                return;
            }
        }

        [RelayCommand]
        private async Task ChiudiPopup_()
        {
            await navigation.ClosePopupAsync();
        }

        [RelayCommand]
        public async static Task GoTo_DichiarazioneAccessibilità_() { await Launcher.Default.OpenAsync(new Uri(SettingsM.DichiarazioneAccessibilità)); }


        #region ChooseRole

        [RelayCommand]
        private async Task Crea_Account_()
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

        #endregion
    }
}
