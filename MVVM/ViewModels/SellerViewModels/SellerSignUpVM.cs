using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PUC.MVVM.Views;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Runtime.CompilerServices;
using PUC.CustomResult;
using Newtonsoft.Json;
using PUC.MVVM.Services.ReCaptcha;
using PUC.MVVM.Utilities;
using Microsoft.Maui.Layouts;
using System.Collections.ObjectModel;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.ViewModels.SharedViewModels;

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
        private bool _isPwd1Hidden = true;

        [ObservableProperty]
        private string _pwd2;

        [ObservableProperty]
        private bool _isPwd2Hidden = true;

        [ObservableProperty]
        private bool _useInsegna;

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

            //Categorie = new ObservableCollection<CategorieM>();

            Load_Categories();
        }

        [RelayCommand]
        public void ShowPwd1() { IsPwd1Hidden = !IsPwd1Hidden; }

        [RelayCommand]
        public void ShowPwd2() { IsPwd2Hidden = !IsPwd2Hidden; }

        [RelayCommand]
        public async Task PIvaUsed_GoToLogin_() { await navigation.NavigateToPage<LoginPage>(); }

        private async Task<Risposta> Load_Categories()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.LoadCategories();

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
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 1.0: {ex.Message}");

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
                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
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
        public async Task<Risposta> Conferma_Dati()
        {
            Risposta objRisposta = new Risposta();
            try
            {

                if (Pwd1.Length >= 8)
                {
                    if (Pwd1 == Pwd2)
                    {
                        Seller.Password = PasswordHasher.HashPassword(Pwd1);
                    }
                    else
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Le password non corrispondono.");
                        return objRisposta;
                    }
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La password deve essere di almeno 8 caratteri.");
                    return objRisposta;
                }

                if (Seller.SelectedAttività.SelectedCategoria == null)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Seleziona una categoria.");
                    return objRisposta;
                }

                if (UseInsegna && string.IsNullOrWhiteSpace(Seller.SelectedAttività.NomeInsegna))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il nome della tua insegna!");
                    return objRisposta;
                }
                else if(!UseInsegna)
                {
                    Seller.SelectedAttività.NomeInsegna = string.Empty;
                }

                objRisposta = await dataPool.ConfermaDati(Seller);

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
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerSignUpViewModel - 3.0: {ex.Message}");
                return objRisposta;
            }
        }
    }
}
