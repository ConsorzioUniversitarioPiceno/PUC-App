using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views;
using PUC.MVVM.Views.Seller.SellerAccess;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentAccess;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace PUC.MVVM.ViewModels.StudentViewModels
{
    public partial class StudentSignUpVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        #region StudentProp

        [ObservableProperty]
        private StudenteM _studente;

        [ObservableProperty]
        private string _uniDomini;

        [ObservableProperty]
        private bool _isUniChoosed;

        [ObservableProperty]
        private int _emailSelectionStart;

        [ObservableProperty]
        private int _emailSelectionLength;

        [ObservableProperty]
        private bool _shouldRefocusEntry;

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
        private bool _isTermsAccepted;

        [ObservableProperty]
        private bool _isInformativaAccepted;

        [ObservableProperty]
        private double _termsBtnOpacity = 0.5;

        [ObservableProperty]
        private double _infBtnOpacity = 0.5;

        #endregion

        #region OTP Prop

        [ObservableProperty]
        private string? _fullOTP = string.Empty;

        public string? OTP1 => FullOTP.Length > 0 ? FullOTP[0].ToString() : "";
        public string? OTP2 => FullOTP.Length > 1 ? FullOTP[1].ToString() : "";
        public string? OTP3 => FullOTP.Length > 2 ? FullOTP[2].ToString() : "";
        public string? OTP4 => FullOTP.Length > 3 ? FullOTP[3].ToString() : "";
        public string? OTP5 => FullOTP.Length > 4 ? FullOTP[4].ToString() : "";
        public string? OTP6 => FullOTP.Length > 5 ? FullOTP[5].ToString() : "";


        private Timer? otpTimer;

        private readonly int OtpTimeoutSeconds = SettingsM.OtpTimer;

        [ObservableProperty]
        private int _otpSecondsLeft;

        [ObservableProperty]
        private bool _isResendEnabled;

        private int otpRequestCount = 0;
        private readonly int MaxOtpRequests = SettingsM.MaxOtpRequest;

        #endregion

        public StudentSignUpVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;

            Studente = dataPool.Studente;

            IsUniChoosed = false;
        }

        [RelayCommand]
        public async Task GoToLogin() { await navigation.NavigateToPage<LoginPage>(); }

        #region RegistrationPage

        public async Task<Risposta> InitializeStudentSignUp()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await dataPool.LoadUni();

                if (objRisposta.Esito)
                {
                    Studente.UniList = dataPool.Studente.UniList;

                    FullOTP = string.Empty;
                }
                else
                {
                    throw new Exception(".1" + objRisposta.Errore.Messaggio);
                }

                objRisposta = await dataPool.GetUrlRegolamento("STUDENTE");

                if (objRisposta.Esito)
                {
                    Studente.Regolamento = dataPool.Studente.Regolamento;
                }
                else
                {
                    throw new Exception(".2" + objRisposta.Errore.Messaggio);
                }

                objRisposta = await dataPool.GetUrlInformativa("STUDENTE");

                if (objRisposta.Esito)
                {
                    Studente.Informativa = dataPool.Studente.Informativa;
                }
                else
                {
                    throw new Exception(".3" + objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await navigation.NavigateToPage<LoginPage>();
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentSignUpVM - InitializeStudentSignUp: {objRisposta.Errore.Messaggio}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public void EnableUniEmail()
        {
            if (Studente.SelectedUni != null)
            {
                IsUniChoosed = true;
            }
        }
        public async Task<bool> CheckEmail()
        {
            if ((!string.IsNullOrEmpty(Studente.Email)) && Studente.SelectedUni != null)
            {
                ShouldRefocusEntry = false;

                // Estrai il dominio dall'email dello studente
                string email = Studente.Email.Trim();

                if (!Regex.IsMatch(email, @"^[A-Za-z0-9!#$%&'*+/=?^_`{|}~.-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$", RegexOptions.CultureInvariant))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Formato email non valido.");
                    return false;
                }

                int index = email.IndexOf('@');
                if (index == -1)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", $"L'email non contiene un dominio valido. I domini validi sono: {Studente.SelectedUni.DominioUniversità}");
                    Studente.Email = string.Empty;
                    return false;
                }
                string domain = email.Substring(index);
                string[] validDomains = Studente.SelectedUni.DominioUniversità.Split('/');

                bool isValid = validDomains.Any(validDomain =>
                    domain.Equals(validDomain, StringComparison.OrdinalIgnoreCase));

                if (!isValid)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", $"Il dominio dell'email non corrisponde. I domini validi sono: {Studente.SelectedUni.DominioUniversità}");
                    // Calcola selezione
                    EmailSelectionStart = index + 1;
                    EmailSelectionLength = email.Length - EmailSelectionStart;
                    ShouldRefocusEntry = true;
                    return false;
                }

                return true;
            }

            return false;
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
        public async Task<Risposta> RichiediOTP_()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                if (string.IsNullOrWhiteSpace(Studente.Nome))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il tuo Nome");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Studente.Cognome))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il tuo Cognome");
                    return objRisposta;
                }

                if (Studente.SelectedUni == null)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Scegli la tua Università");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Studente.Email))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la tua Mail Universitaria");
                    return objRisposta;
                }

                if (ShouldRefocusEntry)
                {
                    return objRisposta; 
                }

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

                Studente.Password = password;

                await navigation.NavigateToModalPage(new SellerSpinnerPage());

                objRisposta = await dataPool.RichiediOTP(Studente.Email);

                if (objRisposta.Esito)
                {

                    dataPool.Studente = Studente;

                    await navigation.GoBackFromModal();
                    await navigation.NavigateToPage<StudentOtpPage>();
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                await navigation.GoBackFromModal();
                await navigation.NavigateToPage<LoginPage>();

                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentSignUpVM - RichiediOTP: {objRisposta.Errore.Messaggio}");
            }

            return objRisposta;
        }

        #endregion

        #region OTPPage
        partial void OnFullOTPChanged(string value)
        {
            OnPropertyChanged(nameof(OTP1));
            OnPropertyChanged(nameof(OTP2));
            OnPropertyChanged(nameof(OTP3));
            OnPropertyChanged(nameof(OTP4));
            OnPropertyChanged(nameof(OTP5));
            OnPropertyChanged(nameof(OTP6));
        }

        public void StartOtpTimer()
        {
            OtpSecondsLeft = OtpTimeoutSeconds;
            IsResendEnabled = false;

            otpTimer?.Dispose();

            otpTimer = new Timer(_ =>
            {
                if (OtpSecondsLeft > 0)
                {
                    OtpSecondsLeft--;
                }

                if (OtpSecondsLeft == 0)
                {
                    IsResendEnabled = true;
                    otpTimer?.Dispose();
                }

            }, null, 0, 1000);
        }

        [RelayCommand]
        public async Task<Risposta> ResendOtp_()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                if (otpRequestCount >= MaxOtpRequests)
                {
                    IsResendEnabled = false;
                    await pucPopupService.ShowAlertAsync("Errore", "Hai raggiunto il limite massimo di richieste OTP.");
                    return objRisposta;
                }

                if (!string.IsNullOrWhiteSpace(Studente.Email))
                {
                    objRisposta = await dataPool.RichiediOTP(Studente.Email);
                }

                if (!objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Invio OTP fallito.");
                    return objRisposta;
                }

                otpRequestCount++;

                StartOtpTimer();

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentSignUpVM - ResendOtp: {objRisposta.Errore.Messaggio}");
            }

            return objRisposta;
        }

        [RelayCommand]  
        public async Task<Risposta> VerifyOtp_()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                if (string.IsNullOrEmpty(FullOTP))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il codice OTP"); 
                    return objRisposta;
                }

                objRisposta = await dataPool.ValidaOTP(FullOTP, Studente.Email);

                if (!objRisposta.Esito)
                {
                    FullOTP = string.Empty;
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
                else
                {
                    await navigation.NavigateToPage<StudentTermsPage>();
                }

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentSignUpVM - VerifyOtp: {objRisposta.Errore.Messaggio}");
            }

            return objRisposta;
        }

        #endregion

        #region T&C/ Informativa Page

        [RelayCommand]
        public void ActivateTermsButton()
        {
            IsTermsAccepted = !IsTermsAccepted;

            if (IsTermsAccepted)
            {
                TermsBtnOpacity = 1;
            }
            else
            {
                TermsBtnOpacity = 0.5;
            }
        }

        [RelayCommand]
        public async Task GoToInformativa_()
        {
            await navigation.NavigateToPage<StudentInformativaPage>();
        }

        [RelayCommand]
        public void ActivateInformativaButton()
        {
            Studente.Privacy = !Studente.Privacy;
        }

        #endregion

        [RelayCommand]
        public async Task<Risposta> Registrati_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                dataPool.Studente.Privacy = Studente.Privacy;

                objRisposta = await dataPool.RegistraStudente();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Registrazione completata con successo.");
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
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpVM - Registrati: {ex.Message}");
                return objRisposta;
            }
        }

    }
}
