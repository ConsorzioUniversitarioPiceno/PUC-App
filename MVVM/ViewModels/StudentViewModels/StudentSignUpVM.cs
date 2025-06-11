using PUC.MVVM.Models;
using PUC.MVVM.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using System.Collections.ObjectModel;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Seller.SellerAccess;
using System.Text.RegularExpressions;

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

        public StudentSignUpVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;

            Studente = new StudenteM
            {
                UniList = new ObservableCollection<UniversitàM>()
            };

            IsUniChoosed = false;
        }

        public async Task<Risposta> InitializeStudentSignUp()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await dataPool.LoadUni();

                if (objRisposta.Esito)
                {
                    Studente.UniList = dataPool.Studente.UniList;    
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentSignUpVM - InitializeStudentSignUp: {ex.Message}");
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
        public async void CheckEmail()
        {
            if ((!string.IsNullOrEmpty(Studente.Email)) && Studente.SelectedUni != null)
            {
                // Estrai il dominio dall'email dello studente
                string email = Studente.Email;
                int index = email.IndexOf('@');
                if (index == -1)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "L'email non contiene un dominio valido");
                    return;
                }
                string domain = email.Substring(index);

                // Dividi la stringa DominioUniversità in base al carattere '/'
                string[] validDomains = Studente.SelectedUni.DominioUniversità.Split('/');

                // Controlla se il dominio dell'email dello studente è presente nell'array di domini validi
                bool isValid = false;
                foreach (string validDomain in validDomains)
                {
                    if (domain.Equals(validDomain, StringComparison.OrdinalIgnoreCase))
                    {
                        isValid = true;
                        break;
                    }
                }

                if (!isValid)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Il dominio dell'email non corrisponde a quello della tua università.");
                    Studente.Email = string.Empty;
                }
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

        [RelayCommand]
        public async Task<Risposta> InviaOTP_()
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

                objRisposta = await dataPool.RichiediOTP(Studente.Email);

                if (objRisposta.Esito)
                {

                  dataPool.Studente = Studente;

                   //await navigation.NavigateToPage(StudentOtpPage) ;
                }
                else
                {
                    await navigation.GoBack();
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentSignUpVM - GoToRegolamento_: {ex.Message}");
            }

            return objRisposta;
        }
    }
}
