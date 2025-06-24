using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentMainMenu;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.StudentViewModels
{
    public partial class StudentMainMenuVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private ContentView _currentPage;

        [ObservableProperty]
        private StudenteM _studente;

        [ObservableProperty]
        private bool _isLoading;

        #region Home 

        //IconColor

        [ObservableProperty]
        private string _homeIconColor;
        [ObservableProperty]
        private string _eventiIconColor;
        [ObservableProperty]
        private string _mapsIconColor;
        [ObservableProperty]
        private string _profileIconColor;

        //SearchbarList

        [ObservableProperty]
        private string? _chiaveAttività = string.Empty;
        [ObservableProperty]
        private string? _chiaveAttivitàOld;
        [ObservableProperty]
        private int _currentAttivitàPage = 0;
        [ObservableProperty]
        private int _pageSize = SettingsM.PageSizeAttivitàList;
        [ObservableProperty]
        private bool _isAttivitàLoading;
        [ObservableProperty]
        private bool _hasMoreItems = true;

        //FotoList
        [ObservableProperty]
        private bool _isFotoListLoading;

        //Offerte

        [ObservableProperty]
        private bool _isOfferteWSListVisible;
        [ObservableProperty]
        private bool _isOfferteWoSListVisible;

        //Social

        [ObservableProperty]
        private bool _isWebSiteVisible;
        [ObservableProperty]
        private bool _isPhoneVisible;
        [ObservableProperty]
        private bool _isInstagramVisible;
        [ObservableProperty]
        private bool _isFacebookVisible;

        #endregion

        #region QrCode

        [ObservableProperty]
        private Timer _countdownTimer;

        [ObservableProperty]
        private bool _isTimerRunning;

        #endregion

        public StudentMainMenuVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Studente = dataPool.Studente;
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

        [RelayCommand]
        public async Task GoBack_ToMainMenu_(string pageName)
        {
            dataPool.Studente.MainMenuPage = pageName;
            await navigation.GoBack();
        }

        [RelayCommand]
        public async Task<Risposta> Navigate(string? pageName)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                IsLoading = true;
                CountdownTimer?.Dispose();

                if (string.IsNullOrWhiteSpace(pageName))
                {
                    pageName = dataPool.Studente.MainMenuPage;

                    if (string.IsNullOrWhiteSpace(pageName))
                    {
                        pageName = "StudentHome";
                    }
                }

                HomeIconColor = EventiIconColor = MapsIconColor = ProfileIconColor = "#999999";

                switch (pageName)
                {
                    case "StudentHome":

                        CurrentAttivitàPage = 0;
                        ChiaveAttività = string.Empty;
                        ChiaveAttivitàOld = null;

                        objRisposta = await dataPool.LoadCategorieStudente();

                        if (objRisposta.Esito)
                        {
                            Studente.CategorieList = dataPool.Studente.CategorieList;

                            if (Studente.CategorieList != null && Studente.CategorieList.Any())
                            {
                                foreach (var categoria in Studente.CategorieList) categoria.IsVisible = false;
                                Studente.CategorieList[1].IsVisible = true;

                                objRisposta = await LoadAttivitàStud_(Studente.CategorieList[1]);
                                if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);
                            }
                        }
                        else
                        {
                            throw new Exception(objRisposta.Errore.Messaggio);
                        }

                        HomeIconColor = "#E65C00";
                        CurrentPage = navigation.GetPageAsync<StudentHomePage>();

                        break;

                    case "StudentEventi":

                        EventiIconColor = "#E65C00";
                        //CurrentPage = navigation.GetPageAsync<StudentEventiPage>();
                        break;

                    case "StudentQRCode":

                        objRisposta = await GenerateQRCode();

                        if (objRisposta.Esito)
                        {
                            await StartTimer();
                        }
                        else
                        {
                            throw new Exception(objRisposta.Errore.Messaggio);
                        }

                        CurrentPage = navigation.GetPageAsync<StudentQRCodePage>();
                        break;

                    case "StudentMaps":

                        MapsIconColor = "#E65C00";
                        CurrentPage = navigation.GetPageAsync<StudentMapsPage>();
                        break;

                    case "StudentProfile":

                        ProfileIconColor = "#E65C00";
                        CurrentPage = navigation.GetPageAsync<StudentProfilePage>();
                        break;
                }

                IsLoading = false;

            }
            catch (Exception ex)
            {
                IsLoading = false;
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - Navigate: {ex.Message}");
            }

            return objRisposta;
        }

        #region Home

        [RelayCommand]
        public void ResetChiave_()
        {
            ChiaveAttività = string.Empty;
        }

        [RelayCommand]
        public async Task<Risposta> LoadAttivitàStud_(CategorieM? categoria = null)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (categoria != null)
                {
                    foreach (var categ in Studente.CategorieList) categ.IsVisible = false;
                    categoria.IsVisible = true;
                }

                if (ChiaveAttivitàOld == null || ChiaveAttività.Trim() != ChiaveAttivitàOld.Trim() || (categoria != null && categoria.IdCategoria != dataPool.Studente.SelectedCategoria.IdCategoria))
                {
                    CurrentAttivitàPage = 0;
                    HasMoreItems = true;
                    ChiaveAttivitàOld = ChiaveAttività;

                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        //if (Studente.AttivitàList != null && Studente.AttivitàList.Any())
                        //{
                        //    Studente.AttivitàList.Clear();
                        //}
                        //else
                        //{
                        //    Studente.AttivitàList = new ObservableCollection<AttivitàM>();
                        //}

                        Studente.AttivitàList = new ObservableCollection<AttivitàM>();
                    });
                }

                if (IsAttivitàLoading || !HasMoreItems) return new Risposta();

                IsAttivitàLoading = true;
                IsLoading = true;

                if (categoria != null) dataPool.Studente.SelectedCategoria = Studente.SelectedCategoria = categoria;

                if (string.IsNullOrEmpty(ChiaveAttività))
                {
                    objRisposta = await dataPool.LoadAttivitàStud(CurrentAttivitàPage, PageSize, "");
                }
                else
                {
                    ChiaveAttività = ChiaveAttività.Trim();

                    if (ChiaveAttività.Length < 4)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La chiave di ricerca deve contenere almeno 4 caratteri.");
                        return objRisposta;
                    }

                    objRisposta = await dataPool.LoadAttivitàStud(CurrentAttivitàPage, PageSize, ChiaveAttività);
                }

                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<AttivitàM>;

                    if (loadedItems == null || loadedItems.Count < PageSize)
                    {
                        HasMoreItems = false;
                    }
                    else
                    {
                        CurrentAttivitàPage++;
                    }

                    Studente.AttivitàList = dataPool.Studente.AttivitàList;

                    if (Studente.AttivitàList == null || !Studente.AttivitàList.Any()) await pucPopupService.ShowAlertAsync("Attenzione", "Nessun Punto Vendita trovato per questa categoria");
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - LoadAttivitàStud: {ex.Message}");
            }

            finally
            {
                IsAttivitàLoading = false;
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task ActivitySelected_(AttivitàM attività)
        {
            dataPool.Studente.SelectedAttività = attività;
            await navigation.NavigateToPage<StudentAttivitàDetailPage>();
        }

        public async Task<Risposta> InitAttivitàDetailPage()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsFotoListLoading = true;

                IsWebSiteVisible = true;
                IsPhoneVisible = false;
                IsInstagramVisible = false;
                IsFacebookVisible = false;

                objRisposta = await LoadDetailAttività();
                if (!objRisposta.Esito) { throw new Exception(objRisposta.Errore.Messaggio); }

                objRisposta = await LoadFotoAttività();
                if (!objRisposta.Esito) { throw new Exception(objRisposta.Errore.Messaggio); }

            }
            catch (Exception ex)
            {

                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - initAttivitàDetailPage: {ex.Message}");
            }
            finally
            {
                IsFotoListLoading = false;
            }

            return objRisposta;

            async Task<Risposta> LoadDetailAttività()
            {
                Risposta objRisposta = new Risposta();
                try
                {
                    objRisposta = await dataPool.GetDetailAttivitàStud();

                    if (objRisposta.Esito)
                    {
                        Studente.SelectedAttività = dataPool.Studente.SelectedAttività;

                        IsOfferteWSListVisible = Studente.SelectedAttività.OfferteWSList?.Any() ?? false;
                        IsOfferteWoSListVisible = Studente.SelectedAttività.OfferteWoSList?.Any() ?? false;
                    }
                    else
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                }

                return objRisposta;
            }

            async Task<Risposta> LoadFotoAttività()
            {
                Risposta objRisposta = new Risposta();
                try
                {
                    objRisposta = await dataPool.GetFotoAttivitàStud();

                    if (objRisposta.Esito)
                    {
                        Studente.SelectedAttività.Logo = dataPool.Studente.SelectedAttività.Logo;
                        Studente.SelectedAttività.FotoList = dataPool.Studente.SelectedAttività.FotoList;
                    }
                    else
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                catch (Exception ex)
                {
                    objRisposta.Esito = false;
                }

                return objRisposta;
            }

        }

        [RelayCommand]
        public async Task<Risposta> ChangeLikeStatus_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.ChangeLikeStatusAttività(!Studente.SelectedAttività.Preferito);

                if (objRisposta.Esito)
                {
                    Studente.SelectedAttività.Preferito = !Studente.SelectedAttività.Preferito;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - ChangeLikeStatus_: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public void ChangeSocialVisibility_(string social)
        {
            IsWebSiteVisible = false;
            IsPhoneVisible = false;
            IsInstagramVisible = false;
            IsFacebookVisible = false;

            switch (social)
            {
                case "WebSite":
                    IsWebSiteVisible = true;
                    break;

                case "Phone":
                    IsPhoneVisible = true;
                    break;

                case "Instagram":
                    IsInstagramVisible = true;
                    break;

                case "Facebook":
                    IsFacebookVisible = true;
                    break;
            }
        }

        [RelayCommand]
        public async Task<Risposta> OffertaTapped_(OffertaM selectedOfferta)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                Studente.SelectedAttività.SelectedOfferta = selectedOfferta;

                if (selectedOfferta.DataFine == null)
                {
                    Studente.SelectedAttività.SelectedOfferta.PopupOffertaDurata = "Questa offerta non ha scadenza";
                }
                else
                {
                    Studente.SelectedAttività.SelectedOfferta.PopupOffertaDurata = $"Offerta valida dal {selectedOfferta.DataInizio:dd/MM/yyyy} al {selectedOfferta.DataFine:dd/MM/yyyy}";
                }

                if (string.IsNullOrEmpty(selectedOfferta.ScontoEuro) && string.IsNullOrEmpty(selectedOfferta.ScontoPercentuale) && selectedOfferta.IsOmaggio)
                {
                    Studente.SelectedAttività.SelectedOfferta.PopupOffertaTipo = "Offerta: prodotto in omaggio";
                }
                else if (!string.IsNullOrEmpty(selectedOfferta.ScontoEuro) && string.IsNullOrEmpty(selectedOfferta.ScontoPercentuale) && !selectedOfferta.IsOmaggio)
                {
                    Studente.SelectedAttività.SelectedOfferta.PopupOffertaTipo = $"Offerta: sconto di {selectedOfferta.ScontoEuro} euro";
                }
                else if (string.IsNullOrEmpty(selectedOfferta.ScontoEuro) && !string.IsNullOrEmpty(selectedOfferta.ScontoPercentuale) && !selectedOfferta.IsOmaggio)
                {
                    Studente.SelectedAttività.SelectedOfferta.PopupOffertaTipo = $"Offerta: sconto del {selectedOfferta.ScontoPercentuale}%";
                }

                await navigation.ShowPopupAsync<StudentOffertaDetailPopup>();

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - OffertaTapped: {ex.Message}");
            }

            return objRisposta;
        }

        #endregion 

        #region Eventi

        #endregion

        #region QrCode

        private async Task StartTimer()
        {
            if (IsTimerRunning) return;

            IsTimerRunning = true;

            Studente.TimeLeft = SettingsM.QRCodeTimer;
            CountdownTimer?.Dispose();

            CountdownTimer = new Timer(async (state) =>
            {
                bool shouldRestart = false;

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    Studente.TimeLeft--;

                    if (Studente.TimeLeft <= 0)
                    {
                        CountdownTimer?.Dispose();
                        shouldRestart = true;
                    }
                });

                if (shouldRestart)
                {
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await GenerateQRCode();
                        await StartTimer();
                    });
                }

            }, null, 1000, 1000);
        }

        public async Task<Risposta> GenerateQRCode()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.GetTokenJWT();

                if (!objRisposta.Esito)
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                Studente.TokenJWT = dataPool.Studente.TokenJWT;

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(Studente.TokenJWT, QRCodeGenerator.ECCLevel.Q);
                    PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
                    byte[] qrCodeBytes = qrCode.GetGraphic(20);

                    Studente.QrCodeImage = ImageSource.FromStream(() => new MemoryStream(qrCodeBytes));
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - GetTokenJWT: {ex.Message}");
            }

            return objRisposta;
        }


        #endregion

        #region Maps

        #endregion

        #region Profile

        #endregion





    }
}
