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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static QRCoder.PayloadGenerator;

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
        private bool _zeroInsegneTrovate = false;
        [ObservableProperty]
        private string? _chiaveAttività = string.Empty;
        //[ObservableProperty]
        //private string? _chiaveAttivitàOld;
        [ObservableProperty]
        private int _currentAttivitàPage = 0;
        [ObservableProperty]
        private int _pageSize = SettingsM.PageSizeAttivitàList;
        [ObservableProperty]
        private bool _isAttivitàLoading;
        [ObservableProperty]
        private bool _hasMoreItems;

        //SearchButton 

        [ObservableProperty]
        private string? _cercaButtonColor;
        [ObservableProperty]
        private bool _canSearch = true;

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
        private bool _isAnySocialVisible;

        [ObservableProperty]
        private bool _isWebSiteIconVisible;
        [ObservableProperty]
        private bool _isPhoneIconVisible;
        [ObservableProperty]
        private bool _isWhatsappIconVisible;
        [ObservableProperty]
        private bool _isInstagramIconVisible;
        [ObservableProperty]
        private bool _isFacebookIconVisible;


        [ObservableProperty]
        private bool _isWebSiteVisible;
        [ObservableProperty]
        private bool _isPhoneVisible;
        [ObservableProperty]
        private bool _isWhatsappVisible;
        [ObservableProperty]
        private bool _isInstagramVisible;
        [ObservableProperty]
        private bool _isFacebookVisible;

        #endregion


        #region Eventi

        [ObservableProperty]
        private bool _zeroEventiTrovati = false;
        [ObservableProperty]
        private string? _chiaveEvento = string.Empty;
        //[ObservableProperty]
        //private string? _chiaveAttivitàOld;
        [ObservableProperty]
        private int _currentEventoPage = 0;
        [ObservableProperty]
        private int _pageSizeEventi = SettingsM.PageSizeAttivitàList;
        [ObservableProperty]
        private bool _isEventoLoading;
        [ObservableProperty]
        private bool _hasMoreEventi;

        #endregion
        #region QrCode

        [ObservableProperty]
        private Timer _countdownTimer;

        [ObservableProperty]
        private bool _isTimerRunning;

        #endregion

        #region Profile

        [ObservableProperty]
        private bool _isAltroSelected;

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

                        HasMoreItems = true;
                        CurrentAttivitàPage = 0;
                        ChiaveAttività = string.Empty;
                        Studente.ChiaveAttivitàOld = null;

                        objRisposta = await dataPool.LoadCategorieStudente();

                        if (objRisposta.Esito)
                        {
                            Studente.CategorieList = dataPool.Studente.CategorieList;

                            if (Studente.CategorieList != null && Studente.CategorieList.Any())
                            {
                                if (Studente.SelectedCategoria != null)
                                {
                                    objRisposta = await LoadAttivitàStud_(Studente.SelectedCategoria);
                                    if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                                    //if (Studente.SelectedCategoria != null)
                                    //{
                                    //    foreach (var categ in Studente.CategorieList) categ.IsVisible = false;

                                    //    var categoriaToShow = Studente.CategorieList.FirstOrDefault(c => c.IdCategoria == Studente.SelectedCategoria.IdCategoria);
                                    //    if (categoriaToShow != null)
                                    //        categoriaToShow.IsVisible = true;
                                    //}
                                }
                                else
                                {
                                    objRisposta = await LoadAttivitàStud_(Studente.CategorieList[1]);
                                    if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);
                                }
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

                        HasMoreEventi = true;
                        CurrentEventoPage = 0;
                        ChiaveEvento = string.Empty;
                        Studente.ChiaveEventoOld = null;

                        objRisposta = await LoadEventiStud_();
                        if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                        EventiIconColor = "#E65C00";
                        CurrentPage = navigation.GetPageAsync<StudentEventiPage>();
                        break;

                    case "StudentQRCode":

                        objRisposta = await GenerateQRCode();

                        if (objRisposta.Esito)
                        {
                            IsTimerRunning = false;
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

                        objRisposta = await dataPool.LoadCorsiDiStudio();
                        if (!objRisposta.Esito) { throw new Exception(objRisposta.Errore.Messaggio); }

                        objRisposta = await dataPool.LoadPreferenze();
                        if (!objRisposta.Esito) { throw new Exception(objRisposta.Errore.Messaggio); }

                        objRisposta = await dataPool.LoadStudente();
                        if (!objRisposta.Esito) { throw new Exception(objRisposta.Errore.Messaggio); }

                        Studente = dataPool.Studente;

                        if (Studente.CorsoDiLaurea != null && Studente.CorsoDiLaurea.NomeCorso == "ALTRO") { IsAltroSelected = true; }


                        if (Studente.Privacy)
                        {
                            Studente.IsPrivacyAccepted = true;

                            Studente.YesRadioButton = true;
                            Studente.NoRadioButton = false;
                        }
                        else
                        {
                            Studente.IsPrivacyAccepted = false;

                            Studente.YesRadioButton = false;
                            Studente.NoRadioButton = true;
                        }

                        CurrentPage = navigation.GetPageAsync<StudentProfilePage>();

                        break;
                }

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - Navigate: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }

            return objRisposta;
        }

        #region Home

        [RelayCommand]
        public async Task ResetChiave_()
        {
            ChiaveAttività = string.Empty;
            Studente.ChiaveAttivitàOld = null;
            await LoadAttivitàStud_(Studente.SelectedCategoria);

            //if (Studente.SelectedCategoria != null)
            //{
            //    foreach (var categ in Studente.CategorieList) categ.IsVisible = false;

            //    var categoriaToShow = Studente.CategorieList.FirstOrDefault(c => c.IdCategoria == Studente.SelectedCategoria.IdCategoria);
            //    if (categoriaToShow != null)
            //        categoriaToShow.IsVisible = true;
            //}
        }

        [RelayCommand]
        public async Task<Risposta> LoadAttivitàStud_(CategorieM? categoria = null)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (Studente.ChiaveAttivitàOld == null || ChiaveAttività.Trim() != Studente.ChiaveAttivitàOld.Trim() || (categoria != null && categoria.IdCategoria != dataPool.Studente.SelectedCategoria.IdCategoria))
                {
                    CurrentAttivitàPage = 0;
                    HasMoreItems = true;
                    Studente.ChiaveAttivitàOld = ChiaveAttività;
                    Studente.AttivitàList = new ObservableCollection<AttivitàM>();
                }

                if (IsAttivitàLoading || !HasMoreItems) return new Risposta();

                IsAttivitàLoading = true;

                if (categoria != null)
                {
                    dataPool.Studente.SelectedCategoria = Studente.SelectedCategoria = categoria;
                }

                ChiaveAttività = ChiaveAttività?.Trim() ?? "";

                objRisposta = await dataPool.LoadAttivitàStud(CurrentAttivitàPage, PageSize, ChiaveAttività);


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

                    ZeroInsegneTrovate = Studente.AttivitàList == null || !Studente.AttivitàList.Any();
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
                if (categoria != null)
                {
                    foreach (var categ in Studente.CategorieList) categ.IsVisible = false;

                    var categoriaToShow = Studente.CategorieList.FirstOrDefault(c => c.IdCategoria == Studente.SelectedCategoria.IdCategoria);
                    if (categoriaToShow != null)
                        categoriaToShow.IsVisible = true;
                }

                IsAttivitàLoading = false;
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task ActivitySelected_(AttivitàM attività)
        {
            dataPool.Studente.SelectedAttività = Studente.SelectedAttività = attività;
            await navigation.NavigateToPage<StudentAttivitàDetailPage>();
        }

        public async Task<Risposta> InitAttivitàDetailPage()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsFotoListLoading = true;

                objRisposta = await LoadDetailAttività();
                if (!objRisposta.Esito)
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                objRisposta = await LoadFotoAttività();
                if (!objRisposta.Esito)
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                if (Studente.SelectedAttività is null)
                {
                    SetIconVisibility(false, false, false, false, false);
                    ChangeSocialVisibility_("");
                    return objRisposta;
                }

                IsWebSiteIconVisible = !string.IsNullOrEmpty(Studente.SelectedAttività.SitoWeb);
                IsPhoneIconVisible = !string.IsNullOrEmpty(Studente.SelectedAttività.Telefono);
                IsWhatsappIconVisible = !string.IsNullOrEmpty(Studente.SelectedAttività.WhatsApp);
                IsInstagramIconVisible = !string.IsNullOrEmpty(Studente.SelectedAttività.Instagram);
                IsFacebookIconVisible = !string.IsNullOrEmpty(Studente.SelectedAttività.Facebook);

                // Mostra il primo valore disponibile
                if (IsWebSiteIconVisible)
                    ChangeSocialVisibility_("WebSite");
                else if (IsPhoneIconVisible)
                    ChangeSocialVisibility_("Phone");
                else if (IsWhatsappIconVisible)
                    ChangeSocialVisibility_("Whatsapp");
                else if (IsInstagramIconVisible)
                    ChangeSocialVisibility_("Instagram");
                else if (IsFacebookIconVisible)
                    ChangeSocialVisibility_("Facebook");
                else
                    ChangeSocialVisibility_("");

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

        private void SetIconVisibility(bool website, bool phone, bool whatsapp, bool instagram, bool facebook)
        {
            IsWebSiteIconVisible = website;
            IsPhoneIconVisible = phone;
            IsWhatsappIconVisible = whatsapp;
            IsInstagramIconVisible = instagram;
            IsFacebookIconVisible = facebook;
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

        [RelayCommand]
        public void ChangeSocialVisibility_(string social)
        {
            IsAnySocialVisible = true;

            IsWebSiteVisible = false;
            IsPhoneVisible = false;
            IsWhatsappVisible = false;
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

                case "Whatsapp":
                    IsWhatsappVisible = true;
                    break;

                case "Instagram":
                    IsInstagramVisible = true;
                    break;

                case "Facebook":
                    IsFacebookVisible = true;
                    break;

                case "":
                    IsAnySocialVisible = false;
                    break;
            }
        }

        [RelayCommand]
        private async Task ApriLinkAsync(string social)
        {
            string? url = social switch
            {
                "WebSite" => Studente.SelectedAttività?.SitoWeb,
                "Instagram" => Studente.SelectedAttività?.Instagram,
                "Facebook" => Studente.SelectedAttività?.Facebook,
                _ => null
            };

            if (string.IsNullOrWhiteSpace(url)) return;

            // se l’utente ha scritto “instagram.com/…”, aggiungiamo lo schema
            if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                url = $"https://{url}";

            await Launcher.Default.OpenAsync(new Uri(url));
        }

        [RelayCommand]
        private async Task Chiama_(string? numero)
        {
            if (string.IsNullOrWhiteSpace(numero)) return;

            PhoneDialer.Default.Open(numero);

            if (PhoneDialer.Default.IsSupported)
                PhoneDialer.Default.Open(numero);
            else
                await pucPopupService.ShowAlertAsync( "Chiamata non disponibile", "Questo dispositivo non supporta l’apertura del dialer.");
        }

        [RelayCommand]
        private async Task ChatWhatsappAsync(string? numero)
        {
            if (string.IsNullOrWhiteSpace(numero)) return;

            // WhatsApp richiede il numero in formato internazionale, senza +
            numero = numero.Replace("+", "").Replace(" ", "");
            var uri = new Uri($"https://wa.me/{numero}");

            if (await Launcher.Default.CanOpenAsync(uri))
                await Launcher.Default.OpenAsync(uri);
            else
                await pucPopupService.ShowAlertAsync("WhatsApp mancante", "Sul dispositivo non è installato WhatsApp.");
        }

        #endregion

        #region Eventi

        //[RelayCommand]
        //public async Task ResetChiave_()
        //{
        //    ChiaveAttività = string.Empty;
        //    Studente.ChiaveAttivitàOld = null;
        //    await LoadAttivitàStud_(Studente.SelectedCategoria);
        //}

        [RelayCommand]
        public async Task<Risposta> LoadEventiStud_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (Studente.ChiaveEventoOld == null || ChiaveEvento.Trim() != Studente.ChiaveEventoOld.Trim())
                {
                    CurrentEventoPage = 0;
                    HasMoreEventi = true;
                    Studente.ChiaveEventoOld = ChiaveEvento;
                    Studente.EventsList = new ObservableCollection<EventoM>();
                }

                if (IsEventoLoading || !HasMoreEventi) return new Risposta();

                IsEventoLoading = true;

                ChiaveEvento = ChiaveEvento?.Trim() ?? "";

                objRisposta = await dataPool.LoadEventoStud(CurrentEventoPage, PageSizeEventi, ChiaveEvento);


                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<EventoM>;

                    if (loadedItems == null || loadedItems.Count < PageSizeEventi)
                    {
                        HasMoreEventi = false;
                    }
                    else
                    {
                        CurrentEventoPage++;
                    }

                    Studente.EventsList = dataPool.Studente.EventsList;

                    ZeroEventiTrovati = Studente.EventsList == null || !Studente.EventsList.Any();
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - LoadAEventiStud: {ex.Message}");
            }

            finally
            {
                IsEventoLoading = false;
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task EventoSelected_(EventoM evento)
        {
            dataPool.Studente.SelectedEvento = Studente.SelectedEvento = evento;
            await navigation.NavigateToPage<StudentEventDetailPage>();
        }

        public async Task<Risposta> InitEventoDetailPage()
        {
            Risposta objRisposta = new Risposta();
            IsLoading = true;
            try
            {
                //objRisposta = await dataPool.GetDetailEvento();

                //if (!objRisposta.Esito)
                //{
                //    throw new Exception(objRisposta.Errore.Messaggio);
                //}
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"StudenteMainMenuVM - InitilizeEventoDetailPage: {ex.Message}");
            }
            finally { IsLoading = false; }

            return objRisposta;
        }

        #endregion

        #region QrCode

        private async Task StartTimer()
        {
            Risposta objRisposta = new Risposta();

            try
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
                            IsTimerRunning = false;
                            shouldRestart = true;
                        }
                    });

                    if (shouldRestart)
                    {
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            objRisposta = await GenerateQRCode();

                            if (objRisposta.Esito)
                            {
                                await StartTimer();
                            }
                            else
                            {
                                await pucPopupService.ShowAlertAsync("Errore", "Impossibile generare nuovo QR Code.");
                            }
                        });
                    }

                }, null, 1000, 1000);
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - StartTimer: {ex.Message}");
            }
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
                PwdButtonTxt = "Cambia Password";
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

        public void CorsoSelected()
        {
            if (Studente.CorsoDiLaureaSelezionato != null)
            {
                Studente.CorsoDiLaurea = Studente.CorsoDiLaureaSelezionato;

                if (Studente.CorsoDiLaurea.NomeCorso == "ALTRO") { IsAltroSelected = true; }
                else
                {
                    IsAltroSelected = false;
                    Studente.AltroCorsoDiLaurea = null;
                }
            }

        }

        [RelayCommand]
        public void ChangeConsentStatus_()
        {
            Studente.Privacy = !Studente.Privacy;

            if (Studente.Privacy)
            {
                Studente.YesRadioButton = true;
                Studente.NoRadioButton = false;
            }
            else
            {
                Studente.YesRadioButton = false;
                Studente.NoRadioButton = true;
            }
        }

        [RelayCommand]
        public async Task<Risposta> OpenInformativa_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.GetUrlInformativa("STUDENTE");

                if (objRisposta.Esito)
                {
                    Studente.Informativa = dataPool.Studente.Informativa;

                    if (!string.IsNullOrEmpty(Studente.Informativa.Valore))
                        await Launcher.Default.OpenAsync(new Uri(Studente.Informativa.Valore));
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - AcceptInformativa_: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> PreferenzaTapped_(CategorieM preferenza)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.ChangePreferenzaStatus(preferenza);

                if (objRisposta.Esito && objRisposta.Risultato is CategorieM result)
                {
                    preferenza.IdPreferenza = result.IdPreferenza;
                    preferenza.IsLiked = !string.IsNullOrEmpty(preferenza.IdPreferenza);
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - PreferenzaTapped_: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> ModifyProfile_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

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

                    dataPool.Studente.Password = password;

                }

                if (Studente.CorsoDiLaurea == null) { Studente.CorsoDiLaurea = new CorsoDiLaureaM(); }

                dataPool.Studente.DataDiNascita = Studente.DataDiNascita;
                dataPool.Studente.Indirizzo = Studente.Indirizzo;
                dataPool.Studente.Telefono = Studente.Telefono;
                dataPool.Studente.CorsoDiLaurea = Studente.CorsoDiLaurea;
                dataPool.Studente.AltroCorsoDiLaurea = Studente.AltroCorsoDiLaurea;
                dataPool.Studente.Privacy = Studente.Privacy;


                objRisposta = await dataPool.ModifyStudente();

                if (objRisposta.Esito)
                {
                    await pucPopupService.ShowAlertAsync("Successo", "Profilo aggiornato con successo");
                    await Navigate("StudentProfile");
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                IsLoading = false;

                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - ModifyProfile: {ex.Message}");
            }

            IsLoading = false;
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
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - Logout: {ex.Message}");

                return objRisposta;
            }
        }

        [RelayCommand]
        public async Task<Risposta> DeleteAccount_()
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
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore StudentMainMenuVM - DeleteAccount: {ex.Message}");

                return objRisposta;
            }
        }

        #endregion
    }
}
