using PUC.MVVM.Models;
using PUC.MVVM.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Services.ReCaptcha;
using System.Collections.ObjectModel;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Seller.SellerAccess;


namespace PUC.MVVM.ViewModels.SellerViewModels
{
    public partial class SellerSignUpVM : ObservableObject
    {
        private readonly IReCaptchaService reCaptcha;
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private bool _isSearchPIVAVisible = true;

        [ObservableProperty]
        private bool _isPIVANotUsed;

        [ObservableProperty]
        private bool _isPIVAUsed;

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

        [ObservableProperty]
        private bool _useInsegna; 

        [ObservableProperty]
        private bool _isTermsAccepted;

        [ObservableProperty]
        private bool _isInformativaAccepted;

        [ObservableProperty]
        private string _urlTerms;

        [ObservableProperty]
        private string _urlInformativa;

        public SellerSignUpVM(IReCaptchaService reCaptchaService, IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            reCaptcha = reCaptchaService;
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;

            Seller = new SellerM
            {
                SelectedAttività = new AttivitàM
                {
                    Categorie = new ObservableCollection<CategorieM>()
                }
            };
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

        [RelayCommand]
        public async Task PIvaUsed_GoToLogin_() { await navigation.NavigateToPage<LoginPage>(); }

        public async Task Load_Terms()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.GetUrlRegolamento("ESERCENTE");

                if (objRisposta.Esito)
                {
                    UrlTerms = objRisposta.Text;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 1.0: {ex.Message}");
            }
        }

        public async Task Load_Informativa()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.GetUrlInformativa("ESERCENTE");

                if (objRisposta.Esito)
                {
                    UrlInformativa = objRisposta.Text;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 1.0: {ex.Message}");
            }
        }

        public async Task<Risposta> Load_Categories()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.LoadCategories(true);

                if (objRisposta.Esito)
                {
                    Seller.SelectedAttività.Categorie = dataPool.Seller.SelectedAttività.Categorie;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    objRisposta.Esito = false;
                    await navigation.NavigateToPage<LoginPage>();
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 2.0: {ex.Message}");

                return objRisposta;
            }
        }

        [RelayCommand]
        public async Task<Risposta> Cerca_Esercente()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                //var captchaToken = await reCaptcha.Verify(Constants.ReCaptchaSiteKey);

                //if (string.IsNullOrEmpty(captchaToken))
                //{
                //    ShowPopup.ShowErrorPopup("Verifica reCAPTCHA fallita");
                //    return;
                //}

                //bool isValidCaptcha = await reCaptcha.Validate(captchaToken);
                //if (!isValidCaptcha)
                //{
                //    ShowPopup.ShowErrorPopup("Validazione reCAPTCHA non riuscita");
                //    return;
                //}

                if (string.IsNullOrEmpty(Seller.PartitaIva))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire la Partita IVA");
                    return objRisposta;
                }

                objRisposta = await dataPool.CercaEsercente(Seller.PartitaIva);

                if (objRisposta.Esito)
                {

                    Seller = dataPool.Seller;

                    if (Seller.Editabile)
                    {
                        IsSearchPIVAVisible = false;
                        IsPIVANotUsed = true;

                    }
                    else
                    {
                        IsSearchPIVAVisible = false;
                        IsPIVAUsed = true;
                    }
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Partita iva non valida");
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 3.0: {ex.Message}");
                return objRisposta;
            }
        }

        [RelayCommand]
        public async Task Get_Regolamento()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (string.IsNullOrWhiteSpace(Seller.Username))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la PEC");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Pwd1))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Password");
                    return;
                }

                if (Pwd1.Length >= 8)
                {
                    if (Pwd1.Trim() == Pwd2.Trim())
                    {
                        Seller.Password = PasswordHasher.HashPassword(Pwd1);
                    }
                    else
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Le password non corrispondono.");
                        return;
                    }
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La password deve essere di almeno 8 caratteri.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Seller.RagioneSociale))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Ragione Sociale");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Seller.Indirizzo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci l'indirizzo");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Seller.Provincia))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Provincia");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Seller.Cap))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il CAP della tua città");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedCategoria.NomeCategoria))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Seleziona una categoria.");
                    return;
                }

                if (UseInsegna && string.IsNullOrWhiteSpace(Seller.SelectedAttività.NomeInsegna))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il nome della tua insegna!");
                    return;
                }
                else if (!UseInsegna)
                {
                    Seller.SelectedAttività.NomeInsegna = string.Empty;
                }

                dataPool.Seller = Seller;
                await navigation.NavigateToPage<SellerTermsPage>();
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 4.0: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task GoTo_Informativa_()
        {
            if (!IsTermsAccepted)
            {
                await pucPopupService.ShowAlertAsync("Errore", "Devi accettare i Termini e Condizioni per proseguire");
                return;
            }

            await navigation.NavigateToPage<SellerInformativaPage>();
        }

        [RelayCommand]
        public async Task<Risposta> Registrati_()
        {
            Risposta objRisposta = new Risposta();
            try
            {

                if (!IsInformativaAccepted)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Devi accettare l'Informativa per proseguire");
                    return objRisposta;
                }

                objRisposta = await dataPool.RegistraEsercente();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Registrazione completata con successo. Verrai trasportato alla schermata di login.");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                    return objRisposta;
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 5.0: {ex.Message}");
                return objRisposta;
            }
        }
    }
}
