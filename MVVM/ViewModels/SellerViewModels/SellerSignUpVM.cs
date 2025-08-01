using PUC.MVVM.Models;
using PUC.MVVM.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using System.Collections.ObjectModel;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Seller.SellerAccess;
using System.Text.RegularExpressions;


namespace PUC.MVVM.ViewModels.SellerViewModels
{
    public partial class SellerSignUpVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        #region Prop

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private bool _isSearchPIVAVisible = true;

        [ObservableProperty]
        private bool _isPIVANotUsed;

        [ObservableProperty]
        private bool _isLoading;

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
        private double _termsBtnOpacity = 0.5;

        [ObservableProperty]
        private double _infBtnOpacity = 0.5;

        [ObservableProperty]
        private bool _pecIsNull;

        [ObservableProperty]
        private bool _pecIsNotNull;

        #endregion

        public SellerSignUpVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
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

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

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

        [RelayCommand] public async Task PIvaUsed_GoToLogin_() { await navigation.NavigateToPage<LoginPage>(); }

        public async Task Load_Terms()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.GetUrlRegolamento("ESERCENTE");

                if (objRisposta.Esito)
                {
                    Seller.Regolamento = dataPool.Seller.Regolamento;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpVM - LoadTerms: {ex.Message}");
                await navigation.NavigateToPage<LoginPage>();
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
                    Seller.Informativa = dataPool.Seller.Informativa;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpVM - LoadInformativa: {ex.Message}");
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
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpVM - LoadCategories: {ex.Message}");
            }

            return objRisposta;
        }

        public async Task<Risposta> Load_Promoter()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.LoadPromoter();

                if (objRisposta.Esito)
                {
                    Seller.PromoterList = dataPool.Seller.PromoterList;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpVM - LoadPromoter: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> SearchSeller_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                string pattern = @"^\d{11}$";

                if (string.IsNullOrEmpty(Seller.PartitaIva))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire la Partita IVA");
                    return objRisposta;
                }
                else if (!Regex.IsMatch(Seller.PartitaIva, pattern))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Formato Partita IVA non valido");
                    return objRisposta;
                }

                IsLoading = true;

                objRisposta = await dataPool.CercaEsercente(Seller.PartitaIva);

                if (objRisposta.Esito)
                {

                    Seller = dataPool.Seller;

                    if (Seller.Editabile)
                    {
                        IsSearchPIVAVisible = false;
                        IsPIVANotUsed = true;

                        if (string.IsNullOrEmpty(Seller.Username) || Seller.Username.Equals("null", StringComparison.OrdinalIgnoreCase))
                        {
                            Seller.Username = string.Empty;

                            PecIsNotNull = false;
                            PecIsNull = true;
                        }
                        else
                        {
                            Seller.Username = Seller.Username.Trim();

                            bool pecValida = Regex.IsMatch(Seller.Username, @"^[A-Za-z0-9._%+-]+@(?:[A-Za-z0-9-]+\.)+[A-Za-z]{2,}$", RegexOptions.IgnoreCase);

                            if (!pecValida)
                            {
                                PecIsNotNull = false;
                                PecIsNull = true;

                                await pucPopupService.ShowAlertAsync("Attenzione", "Formato PEC non corretto. Inserire PEC valida");
                            }
                            else
                            {
                                // PEC valida
                                PecIsNotNull = true;
                                PecIsNull = false;
                            }
                        }

                    }
                    else
                    {
                        IsSearchPIVAVisible = false;
                        IsPIVAUsed = true;
                    }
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
                await pucPopupService.ShowAlertAsync("Errore", $"Errore SellerSignUpVM - CercaInfoEsercente: {ex.Message}");
                return objRisposta;
            }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        public async Task GoToRegolamento_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (string.IsNullOrWhiteSpace(Seller.Username))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la PEC");
                    return;
                }
                else if (!Regex.IsMatch(Seller.Username, @"^[A-Za-z0-9._%+-]+@(?:[A-Za-z0-9-]+\.)+[A-Za-z]{2,}$", RegexOptions.IgnoreCase))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "PEC non valida");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Pwd1))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Password");
                    return;
                }

                string password = Pwd1.Trim();
                string confirmPassword = Pwd2.Trim();

                // Verifica se la password soddisfa i criteri di sicurezza
                string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#\$%\^&\*])(?=.{8,})";

                if (!Regex.IsMatch(password, pattern))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La password deve contenere almeno 8 caratteri, inclusi una lettera maiuscola, una minuscola, un numero e un carattere speciale.");
                    return;
                }

                // Verifica se le password corrispondono
                if (password != confirmPassword)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Le password non corrispondono.");
                    return;
                }

                Seller.Password = password;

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

                if (string.IsNullOrWhiteSpace(Seller.Città))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci la Città");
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

                if (Seller.SelectedAttività.SelectedCategoria == null || string.IsNullOrWhiteSpace(Seller.SelectedAttività.SelectedCategoria.NomeCategoria))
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

                if (!string.IsNullOrEmpty(Seller.Promoter))
                {
                    var promoCode = Seller.Promoter.Trim();

                    if ((Seller.PromoterList != null && !Seller.PromoterList.Contains(promoCode)) || Seller.PromoterList == null)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Codice Promoter non valido");
                        return;
                    }
                }

                dataPool.Seller = Seller;
                await navigation.NavigateToPage<SellerTermsPage>();
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpVM - 4.0: {ex.Message}");
            }
        }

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
            await navigation.NavigateToPage<SellerInformativaPage>();
        }

        [RelayCommand]
        public void ActivateInformativaButton()
        {
            IsInformativaAccepted = !IsInformativaAccepted;

            if (IsInformativaAccepted)
            {
                InfBtnOpacity = 1;
            }
            else
            {
                InfBtnOpacity = 0.5;
            }
        }

        [RelayCommand]
        public async Task<Risposta> Registrati_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                dataPool.Seller.Informativa = Seller.Informativa;

                objRisposta = await dataPool.RegistraEsercente();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Registrazione completata con successo. Le sarà inviata un'email di verifica all'indirizzo PEC fornito, contenente un link per completare la procedura. La verifica deve essere effettuata entro 15 giorni.");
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
