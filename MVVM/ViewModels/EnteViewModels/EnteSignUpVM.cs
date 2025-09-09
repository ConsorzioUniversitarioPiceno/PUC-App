using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
using PUC.MVVM.Views.Ente;
using PUC.MVVM.Views.Ente.EnteAccess;
using PUC.MVVM.Views.SharedView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.EnteViewModels
{
    public partial class EnteSignUpVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        #region Prop 

        [ObservableProperty]
        private EnteM _ente;

        [ObservableProperty]
        private bool _applicationFound;

        [ObservableProperty]
        private bool _noApplicationFound;

        [ObservableProperty]
        private bool _noEnteFound;

        [ObservableProperty]
        private bool _noAddressFound;

        [ObservableProperty]
        private bool _isTermsAccepted;

        [ObservableProperty]
        private bool _isInformativaAccepted;

        [ObservableProperty]
        private double _termsBtnOpacity = 0.5;

        [ObservableProperty]
        private double _infBtnOpacity = 0.5;

        #endregion

        public EnteSignUpVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;

            Ente = dataPool.Ente;

            ApplicationFound = true;
            NoApplicationFound = false;
            NoEnteFound = false;
            NoAddressFound = false;
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }
        [RelayCommand] public async Task GoToLogin_() { await navigation.NavigateToPage<LoginPage>(); }

        public async Task Load_Terms()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.GetUrlRegolamento("ENTE");

                if (objRisposta.Esito)
                {
                    Ente.Regolamento = dataPool.Ente.Regolamento;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteSignUpVM - LoadTerms: {ex.Message}");
                await navigation.NavigateToPage<LoginPage>();
            }
        }

        public async Task Load_Informativa()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.GetUrlInformativa("ENTE");

                if (objRisposta.Esito)
                {
                    Ente.Informativa = dataPool.Ente.Informativa;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteSignUpVM - LoadInformativa: {ex.Message}");
                await navigation.NavigateToPage<LoginPage>();
            }
        }

        [RelayCommand]
        public async Task<Risposta> SearchEnte_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                string pattern = @"^\d{11}$";

                if (string.IsNullOrEmpty(Ente.CodiceFiscale))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire il Codice Fiscale");
                    return objRisposta;
                }
                else if (!Regex.IsMatch(Ente.CodiceFiscale, pattern))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Formato Codice Fiscale non valido");
                    return objRisposta;
                }

                await navigation.NavigateToModalPage(new EnteSpinnerPage());

                objRisposta = await dataPool.CercaEnte(Ente.CodiceFiscale);

                if (objRisposta.Esito)
                {
                    Ente = dataPool.Ente;

                    ApplicationFound = false;
                    NoApplicationFound = false;
                    NoEnteFound = false;
                    NoAddressFound = false;

                    switch (Ente.StatoCandidatura)
                    {
                        case "0":

                            NoApplicationFound = true;

                            if(string.IsNullOrEmpty(Ente.Indirizzo)) NoAddressFound = true;

                            await navigation.GoBackFromModal();

                            break;

                        case "1":

                            await navigation.GoBackFromModal();
                            await navigation.ShowPopupAsync<CandidaturaApprovata>();
                            await navigation.NavigateToPage<LoginPage>();

                            break;

                        case "2":

                            await navigation.GoBackFromModal();
                            await navigation.ShowPopupAsync<CandidaturaInCorsoPage>();
                            await navigation.NavigateToPage<LoginPage>();

                            break;

                        case "3":

                            await navigation.GoBackFromModal();
                            await navigation.ShowPopupAsync<CandidaturaRifiutata>();
                            await navigation.NavigateToPage<LoginPage>();

                            break;

                        case "4":

                            NoEnteFound = true;

                            await navigation.GoBackFromModal();

                            break;

                    }
                }
                else
                {
                    await navigation.GoBackFromModal();
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                return objRisposta;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Errore", $"SellerSignUpVM - SearchEnte_: {ex.Message}");
                return objRisposta;
            }
        }

        [RelayCommand] public async static Task ContattaCUP_() { await Launcher.Default.OpenAsync(new Uri(SettingsM.CupContatti)); }

        [RelayCommand]
        public async Task GoToRegolamento_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                string patternCF = @"^\d{11}$";

                if (string.IsNullOrEmpty(Ente.CodiceFiscale))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Inserire il Codice Fiscale");
                    return ;
                }
                else if (!Regex.IsMatch(Ente.CodiceFiscale, patternCF))
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Formato Codice Fiscale non valido");
                    return ;
                }

                if (string.IsNullOrWhiteSpace(Ente.Nome))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una Denominazione per l'Ente");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Ente.Indirizzo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un indirizzo per l'Ente");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Ente.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per l'Ente");
                    return;
                }

                string telefono = Ente.Telefono?.Trim();

                const string telefonoPattern = @"^(?:\+?39|0039)?\s*(?:0\d{2,4}|3\d{2})(?:[\s.\-]?\d){5,8}$";

                if (string.IsNullOrWhiteSpace(telefono))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Il numero di telefono è obbligatorio.");
                    return;
                }

                if (!Regex.IsMatch(telefono, telefonoPattern))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Numero di telefono non valido.");
                    return;
                }

                string email = Ente.EmailReferente?.Trim();
                const string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (string.IsNullOrWhiteSpace(email))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "L'email del referente è obbligatoria.");
                    return;
                }

                if (!Regex.IsMatch(email, emailPattern))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Formato email non valido.");
                    return;
                }

                dataPool.Ente.CodiceFiscale = Ente.CodiceFiscale;
                dataPool.Ente.Nome = Ente.Nome;
                dataPool.Ente.Descrizione = Ente.Descrizione;
                dataPool.Ente.Indirizzo = Ente.Indirizzo;
                dataPool.Ente.Telefono = Ente.Telefono;
                dataPool.Ente.EmailReferente = Ente.EmailReferente;

                await navigation.NavigateToPage<EnteTermsPage>();
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteSignUpVM - GoToRegolamento_: {ex.Message}");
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

        [RelayCommand] public async Task GoToInformativa_() { await navigation.NavigateToPage<EnteInformativaPage>(); }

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
        public async Task<Risposta> InviaCandidatura_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.InviaCandidatura();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Candidatura inviata con successo.");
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
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteSignUpVM - InviaCandidatura: {ex.Message}");
                return objRisposta;
            }
        }
    }
}
