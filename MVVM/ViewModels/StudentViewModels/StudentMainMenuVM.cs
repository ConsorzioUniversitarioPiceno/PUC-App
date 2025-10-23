using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.GoogleMaps;
using Microsoft.Maui.Devices.Sensors;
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
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.StudentViewModels
{
    public partial class StudentMainMenuVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;
        private readonly IMapOpener mapOpener;

        [ObservableProperty]
        private ContentView _currentPage;

        [ObservableProperty]
        private StudenteM _studente;

        [ObservableProperty]
        private bool _isLoading;

        #region feedback

        [ObservableProperty]
        private double _rating = 0;

        public string Star0HalfColor => Rating >= 0.5 ? "#FFD700" : "#D3D3D3";
        public string Star1Color => Rating >= 1 ? "#FFD700" : "#D3D3D3";
        public string Star1HalfColor => Rating >= 1.5 ? "#FFD700" : "#D3D3D3";
        public string Star2Color => Rating >= 2 ? "#FFD700" : "#D3D3D3";
        public string Star2HalfColor => Rating >= 2.5 ? "#FFD700" : "#D3D3D3";
        public string Star3Color => Rating >= 3 ? "#FFD700" : "#D3D3D3";
        public string Star3HalfColor => Rating >= 3.5 ? "#FFD700" : "#D3D3D3";
        public string Star4Color => Rating >= 4 ? "#FFD700" : "#D3D3D3";
        public string Star4HalfColor => Rating >= 4.5 ? "#FFD700" : "#D3D3D3";
        public string Star5Color => Rating >= 5 ? "#FFD700" : "#D3D3D3";

        #endregion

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
        //private int _Studente.CurrentAttivitàPage = 0;
        [ObservableProperty]
        private int _pageSize = SettingsM.PageSizeAttivitàList;
        [ObservableProperty]
        private bool _isAttivitàLoading;
        //[ObservableProperty]
        //private bool _hasMoreItems;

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
        private int _pageSizeEventi = SettingsM.PageSizeAttivitàList;
        [ObservableProperty]
        private bool _isEventoLoading;

        [ObservableProperty]
        private string? _prenotaBtnTxt;
        [ObservableProperty]
        private bool _isSoldOut;
        [ObservableProperty]
        private string? _prenotaBtnColor;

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

        public StudentMainMenuVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService, IMapOpener cMapOpener)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;
            mapOpener = cMapOpener;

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
                dataPool.IsAppReady = true;

                if (dataPool.Push.IsFromNotification)
                {
                    dataPool.Push.IsFromNotification = false;

                    switch (dataPool.Push.Tipo)
                    {
                        case "feedback":

                            Risposta feedbackRisposta = await Navigate("StudentHome");

                            if (feedbackRisposta.Esito)
                            {
                                await GoToBacheca_();

                                var idFeedback = dataPool.Push.Id;
                                var feedback = Studente.FeedbackList.FirstOrDefault(f => f.Id == idFeedback);

                                if (feedback != null)
                                {
                                    dataPool.Studente.Feedback = Studente.Feedback = feedback;

                                    await navigation.NavigateToPage<StudentFeedbackPage>();
                                }
                                else
                                {
                                    await pucPopupService.ShowAlertAsync("Attenzione", $"Feedback non trovato o già valutato");
                                }
                            }

                            break;

                        case "insegna":

                            Risposta insegnaRisposta = await Navigate("StudentHome");

                            if (insegnaRisposta.Esito)
                            {
                                var idInsegna = dataPool.Push.Id;

                                Studente.SelectedAttività = new();
                                dataPool.Studente.SelectedAttività.IdInsegna = Studente.SelectedAttività.IdInsegna = idInsegna;

                                await navigation.NavigateToPage<StudentAttivitàDetailPage>();
                            }

                            break;

                        case "ente":

                            Risposta enteRisposta = await Navigate("StudentEventi");

                            if (enteRisposta.Esito)
                            {
                                var idEvento = dataPool.Push.Id;

                                Studente.SelectedEvento = new();

                                dataPool.Studente.SelectedEvento.IdEvento = Studente.SelectedEvento.IdEvento = idEvento;

                                enteRisposta = await dataPool.LoadDetailEventoStud();

                                if (!enteRisposta.Esito) throw new Exception(enteRisposta.Errore.Messaggio);

                                Studente.SelectedEvento = dataPool.Studente.SelectedEvento;

                                await navigation.NavigateToPage<StudentEventDetailPage>();
                            }

                            break;

                    }

                    return objRisposta;
                }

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

                        Studente.ChiaveAttivitàOld = null;
                        objRisposta = await dataPool.LoadBacheca();
                        if (objRisposta.Esito)
                        {
                            Studente.NotificationNumber = dataPool.Studente.NotificationNumber;
                            Studente.IsNotificationCircleVisible = Studente.NotificationNumber > 0;
                        }

                        Studente.HasMoreItems = true;
                        Studente.CurrentAttivitàPage = 0;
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

                        Studente.HasMoreEventi = true;
                        Studente.CurrentEventoPage = 0;
                        Studente.ChiaveEvento = string.Empty;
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

                        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                        if (status != PermissionStatus.Granted)
                            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                        if (status != PermissionStatus.Granted)
                        {
                            bool openSettings = await pucPopupService.ShowConfirmationAsync(
                                "Permessi",
                                "È necessario concedere i permessi di localizzazione per visualizzare la mappa. Vuoi aprire le Impostazioni e modificarli?"
                            );
                            if (openSettings) AppInfo.ShowSettingsUI();

                            objRisposta.Esito = false;
                            await Navigate("StudentHome");
                            return objRisposta;
                        }

                        try
                        {
                            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                            _ = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Low), cts.Token);
                        }
                        catch (FeatureNotEnabledException)
                        {
                            await pucPopupService.ShowAlertAsync(
                                "Servizi di localizzazione disattivati",
                                "Attiva i servizi di localizzazione (GPS) nelle impostazioni del dispositivo e riprova."
                            );
                            objRisposta.Esito = false;
                            await Navigate("StudentHome");
                            return objRisposta;
                        }

                        objRisposta = await GetUserLocationAsync();
                        if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                        objRisposta = await LoadAttivitàInMaps(Studente.Latitudine, Studente.Longitudine, SettingsM.DefaultRadius);
                        if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                        objRisposta = await LoadEventiInMaps(Studente.Latitudine, Studente.Longitudine, SettingsM.DefaultRadius);
                        if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                        BuildPins();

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

                objRisposta.Esito = true;

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - Navigate: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }

            return objRisposta;
        }

        #region Feedback

        [RelayCommand]
        public async Task GoToBacheca_()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                objRisposta = await dataPool.LoadBacheca();

                if (objRisposta.Esito)
                {
                    Studente.FeedbackList = dataPool.Studente.FeedbackList;

                    if (!Studente.FeedbackList.Any()) Studente.ZeroFeedbackTrovati = true;
                    else Studente.ZeroFeedbackTrovati = false;
                }

                await navigation.NavigateToPage<StudentBachecaPage>();

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"GoToBacheca_: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task SelectFeedback_(FeedbackM feedback)
        {
            dataPool.Studente.Feedback = Studente.Feedback = feedback;
            await navigation.NavigateToPage<StudentFeedbackPage>();
        }

        partial void OnRatingChanged(double value)
        {
            OnPropertyChanged(nameof(Star1Color));
            OnPropertyChanged(nameof(Star2Color));
            OnPropertyChanged(nameof(Star3Color));
            OnPropertyChanged(nameof(Star4Color));
            OnPropertyChanged(nameof(Star5Color));
        }

        [RelayCommand]
        private void SetRating(string rating)
        {
            if (double.TryParse(rating, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                Rating = result;
            }
        }

        [RelayCommand]
        public async Task<Risposta> InviaFeedback_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                Studente.Feedback.Valutazione = Rating.ToString();
                dataPool.Studente.Feedback = Studente.Feedback;

                objRisposta = await dataPool.SendFeedback();
                if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                await pucPopupService.ShowAlertAsync("Grazie", "Il tuo Feedback è stato inviato con successo");

                objRisposta = await dataPool.LoadBacheca();

                if (objRisposta.Esito)
                {
                    Studente.FeedbackList = dataPool.Studente.FeedbackList;

                    if (!Studente.FeedbackList.Any()) Studente.ZeroFeedbackTrovati = true;
                    else Studente.ZeroFeedbackTrovati = false;
                }

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"PrenotaEvento: {ex.Message}");
            }
            finally
            {
                await GoBack_();
            }

            return objRisposta;
        }

        #endregion

        #region Home

        [RelayCommand]
        public async Task ResetChiave_()
        {
            ChiaveAttività = string.Empty;
            Studente.ChiaveAttivitàOld = null;
            await LoadAttivitàStud_(Studente.SelectedCategoria);
        }

        [RelayCommand]
        public async Task<Risposta> NextCategoria_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (IsLoading) return objRisposta;

                IsLoading = true;

                int delta = +1;
                var list = Studente?.CategorieList;
                if (list == null || list.Count == 0) return objRisposta;

                if (Studente.SelectedCategoria == null) return objRisposta;

                int currentIndex = list.ToList().FindIndex(c => c.IdCategoria == Studente.SelectedCategoria.IdCategoria);

                if (currentIndex < 0)
                {
                    currentIndex = 0;
                }

                int newIndex = (currentIndex + delta) % list.Count;
                if (newIndex < 0) newIndex += list.Count;

                var newCat = list[newIndex];

                objRisposta = await LoadAttivitàStud_(newCat);
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - NextCategoria_: {ex.Message}");
                }
            }
            finally
            {
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> PrevCategoria_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (IsLoading) return objRisposta;

                IsLoading = true;

                int delta = -1;
                var list = Studente?.CategorieList;
                if (list == null || list.Count == 0) return objRisposta;

                if (Studente.SelectedCategoria == null) return objRisposta;


                int currentIndex = list.ToList().FindIndex(c => c.IdCategoria == Studente.SelectedCategoria.IdCategoria);

                if (currentIndex < 0)
                {
                    currentIndex = 0;
                }

                int newIndex = (currentIndex + delta) % list.Count;
                if (newIndex < 0) newIndex += list.Count;

                var newCat = list[newIndex];

                objRisposta = await LoadAttivitàStud_(newCat);
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - PrevCategoria_: {ex.Message}");
                }
            }

            finally
            {
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> LoadAttivitàStud_(CategorieM? categoria = null)
        {
            bool entered = false;

            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (Studente.ChiaveAttivitàOld == null || ChiaveAttività.Trim() != Studente.ChiaveAttivitàOld.Trim() || (categoria != null && categoria.IdCategoria != dataPool.Studente.SelectedCategoria.IdCategoria))
                {
                    Studente.CurrentAttivitàPage = 0;
                    Studente.HasMoreItems = true;
                    Studente.ChiaveAttivitàOld = ChiaveAttività;
                    Studente.AttivitàList = new ObservableCollection<AttivitàM>();
                }

                if (IsAttivitàLoading || !Studente.HasMoreItems) return objRisposta;

                IsAttivitàLoading = true;
                entered = true;

                if (categoria != null)
                {
                    dataPool.Studente.SelectedCategoria = Studente.SelectedCategoria = categoria;
                }

                ChiaveAttività = ChiaveAttività?.Trim() ?? "";

                objRisposta = await dataPool.LoadAttivitàStud(Studente.CurrentAttivitàPage, PageSize, ChiaveAttività);

                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<AttivitàM>;

                    if (loadedItems == null || loadedItems.Count < PageSize)
                    {
                        Studente.HasMoreItems = false;
                    }
                    else
                    {
                        Studente.CurrentAttivitàPage++;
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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - LoadAttivitàStud: {ex.Message}");
                }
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

                if (entered) IsAttivitàLoading = false;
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
                IsLoading = true;
                IsFotoListLoading = true;

                if (!Studente.SelectedAttività.IsAlreadyLoaded)
                {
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
                }
                else Studente.SelectedAttività.IsAlreadyLoaded = false;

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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - InitAttivitàDetailPage: {ex.Message}");
                }
            }
            finally
            {
                IsLoading = false;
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

                        if (Studente.SelectedAttività.OfferteWoSList != null)
                        {
                            Studente.SelectedAttività.OfferteWoSList = new ObservableCollection<OffertaM>(
                                Studente.SelectedAttività.OfferteWoSList.OrderBy(o => o.DataFine)
                            );
                        }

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
        public void OpenInMaps_()
        {
            if (IsFotoListLoading) return;
            mapOpener.OpenAsync(Studente.SelectedAttività.Latitudine, Studente.SelectedAttività.Longitudine, Studente.SelectedAttività.NomeInsegna);
        }

        [RelayCommand]
        public async Task<Risposta> ChangeLikeStatus_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (IsFotoListLoading) return objRisposta;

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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - ChangeLikeStatus_: {ex.Message}");
                }

            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> OffertaTapped_(OffertaM selectedOfferta)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (IsFotoListLoading) return objRisposta;

                Studente.SelectedAttività.IsAlreadyLoaded = true;

                if (selectedOfferta.DataFine == null)
                {
                    selectedOfferta.PopupOffertaDurata = "";
                    selectedOfferta.PopupBgColor = "#E65C00";
                }
                else
                {
                    selectedOfferta.PopupOffertaDurata = $"Offerta valida fino al {selectedOfferta.DataFine:dd/MM/yyyy}";
                    selectedOfferta.PopupBgColor = "#228B22";
                }

                if (string.IsNullOrEmpty(selectedOfferta.ScontoEuro) && string.IsNullOrEmpty(selectedOfferta.ScontoPercentuale) && selectedOfferta.IsOmaggio)
                {
                    selectedOfferta.PopupOffertaTipo = "Offerta: prodotto/servizio in omaggio";
                }
                else if (!string.IsNullOrEmpty(selectedOfferta.ScontoEuro) && string.IsNullOrEmpty(selectedOfferta.ScontoPercentuale) && !selectedOfferta.IsOmaggio)
                {
                    selectedOfferta.PopupOffertaTipo = $"Offerta: sconto di {selectedOfferta.ScontoEuro} euro";
                }
                else if (string.IsNullOrEmpty(selectedOfferta.ScontoEuro) && !string.IsNullOrEmpty(selectedOfferta.ScontoPercentuale) && !selectedOfferta.IsOmaggio)
                {
                    selectedOfferta.PopupOffertaTipo = $"Offerta: sconto del {selectedOfferta.ScontoPercentuale}%";
                }

                Studente.SelectedAttività.SelectedOfferta = selectedOfferta;

                //await navigation.ShowPopupAsync<StudentOffertaDetailPopup>();
                await navigation.ShowBottomSheetAsync<StudentOffertaDetailBottomSheet>();

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - OffertaTapped: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand] public async Task ClosePopup_() { await navigation.ClosePopupAsync(); }

        [RelayCommand] public async Task CloseBottomSheet_() { await navigation.CloseBottomSheetAsync(); }

        private void SetIconVisibility(bool website, bool phone, bool whatsapp, bool instagram, bool facebook)
        {
            IsWebSiteIconVisible = website;
            IsPhoneIconVisible = phone;
            IsWhatsappIconVisible = whatsapp;
            IsInstagramIconVisible = instagram;
            IsFacebookIconVisible = facebook;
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
        private async Task ApriLink_(string social)
        {
            if (IsFotoListLoading) return;
            try
            {
                IsLoading = true;

                string? url = social switch
                {
                    "WebSite" => Studente.SelectedAttività?.SitoWeb,
                    "Instagram" => Studente.SelectedAttività?.Instagram,
                    "Facebook" => Studente.SelectedAttività?.Facebook,
                    _ => null
                };

                if (string.IsNullOrWhiteSpace(url)) return;

                if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    url = $"https://{url}";

                await Launcher.Default.OpenAsync(new Uri(url));
            }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        private async Task Chiama_(string? numero)
        {
            if (IsFotoListLoading) return;

            if (string.IsNullOrWhiteSpace(numero)) return;

            PhoneDialer.Default.Open(numero);

            if (PhoneDialer.Default.IsSupported)
                PhoneDialer.Default.Open(numero);
            else
                await pucPopupService.ShowAlertAsync("Chiamata non disponibile", "Questo dispositivo non supporta l’apertura del dialer.");
        }

        [RelayCommand]
        private async Task ChatWhatsappAsync(string? numero)
        {
            if (IsFotoListLoading) return;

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

        [RelayCommand]
        public async Task<Risposta> LoadEventiStud_()
        {
            bool entered = false;

            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (Studente.ChiaveEventoOld == null || Studente.ChiaveEvento != Studente.ChiaveEventoOld)
                {
                    Studente.CurrentEventoPage = 0;
                    Studente.HasMoreEventi = true;
                    Studente.ChiaveEventoOld = Studente.ChiaveEvento;
                    Studente.EventsList = new ObservableCollection<EventoM>();
                }

                if (IsEventoLoading || !Studente.HasMoreEventi) return objRisposta;

                IsEventoLoading = true;
                entered = true;

                Studente.ChiaveEvento = Studente.ChiaveEvento?.Trim() ?? "";

                objRisposta = await dataPool.LoadEventoStud(Studente.CurrentEventoPage, PageSizeEventi, "");


                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<EventoM>;

                    if (loadedItems == null || loadedItems.Count < PageSizeEventi)
                    {
                        Studente.HasMoreEventi = false;
                    }
                    else
                    {
                        Studente.CurrentEventoPage++;
                    }

                    Studente.EventsList = dataPool.Studente.EventsList;

                    Studente.ZeroEventiTrovati = Studente.EventsList == null || !Studente.EventsList.Any();
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - LoadEventiStud: {ex.Message}");
                }

            }
            finally
            {
                if (entered) IsEventoLoading = false;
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
            try
            {
                IsLoading = true;

                objRisposta = await dataPool.LoadDetailEventoStud();

                if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                Studente.SelectedEvento = dataPool.Studente.SelectedEvento;

                if (Studente.SelectedEvento.Orario == null)
                {
                    Studente.SelectedEvento.IsSingleDay = false;
                    Studente.SelectedEvento.IsMultiDay = true;

                    BuildEventDays();
                }
                else if (Studente.SelectedEvento.DataFine == null)
                {
                    Studente.SelectedEvento.IsSingleDay = true;
                    Studente.SelectedEvento.IsMultiDay = false;
                }

                Studente.SelectedEvento.HasLimitedSeats = int.TryParse(Studente.SelectedEvento.TotalSeats, out var total) && total > 0;

                if (Studente.SelectedEvento.HasLimitedSeats)
                {
                    PrenotaBtnTxt = "Prenota";

                    if (!string.IsNullOrEmpty(Studente.SelectedEvento.BookedSeats) && int.Parse(Studente.SelectedEvento.TotalSeats) == int.Parse(Studente.SelectedEvento.BookedSeats))
                    {
                        PrenotaBtnColor = "#AAAAAA";
                        IsSoldOut = true;
                    }
                    else
                    {
                        PrenotaBtnColor = "#E65C00";
                        IsSoldOut = false;
                    }

                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - LoadEventiStud: {ex.Message}");
                }

            }
            finally
            {
                IsLoading = false;
            }

            return objRisposta;

            void BuildEventDays()
            {
                if (Studente.SelectedEvento.DataFine is null) return;

                var start = Studente.SelectedEvento.Data.Date;
                var end = Studente.SelectedEvento.DataFine.Value.Date;

                // Normalizza liste Chiusure / Prenotazioni (solo parte Data)
                var chiusure = Studente.SelectedEvento.Chiusure?
                                    .Select(d => d.Date)
                                    .ToHashSet() ?? new HashSet<DateTime>();

                var prenotazioni = Studente.SelectedEvento.Prenotazioni?
                                        .Select(d => d.Date)
                                        .ToHashSet() ?? new HashSet<DateTime>();

                // Inizializza la collection se nulla
                Studente.SelectedEvento.DateEventoList = new ObservableCollection<EventDayM>();

                for (var d = start; d <= end; d = d.AddDays(1))
                {
                    if (!chiusure.Contains(d))
                    {
                        var day = new EventDayM
                        {
                            DataGiornata = d,
                            //IsClosed = chiusure.Contains(d),
                            IsBooked = prenotazioni.Contains(d)
                        };

                        if (!day.IsBooked && !day.IsSoldOut) day.CanBook = true;
                        else { day.CanBook = false; }
                    
                        Studente.SelectedEvento.DateEventoList.Add(day);
                    }
                }
            }
        }

        [RelayCommand]
        public void OpenEventoInMaps_()
        {
            mapOpener.OpenAsync(Studente.SelectedEvento.Latitudine, Studente.SelectedEvento.Longitudine, Studente.SelectedEvento.Titolo);
        }

        [RelayCommand]
        public async Task<Risposta> PrenotaEvento_(EventDayM? eventDay)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (Studente.SelectedEvento.IsMultiDay)
                {
                    if (eventDay.IsSoldOut)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "L'Evento è SoldOut in questa data");
                        return objRisposta;
                    }
                    else if (eventDay.IsClosed)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "L'Evento non è disponibile in questa data");
                        return objRisposta;
                    }
                    else
                    {
                        dataPool.Studente.SelectedEvento.DataPrenotazione = Studente.SelectedEvento.DataPrenotazione = eventDay.DataGiornata;
                    }
                }
                else { dataPool.Studente.SelectedEvento.DataPrenotazione = Studente.SelectedEvento.DataPrenotazione = Studente.SelectedEvento.Data; }

                objRisposta = await dataPool.PrenotaEvento();
                if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                Studente.SelectedEvento.IsBooked = true;
                if (Studente.SelectedEvento.IsMultiDay)
                {
                    eventDay.IsBooked = true;
                    eventDay.CanBook = false;
                }

                await pucPopupService.ShowAlertAsync("Prenotazione effettuata", "La prenotazione all'evento è stata effettuata con successo.");
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();

                }
                else if (objRisposta.Errore.Numero == "400")
                {
                    eventDay.IsSoldOut = true;
                    eventDay.CanBook = false;

                    await pucPopupService.ShowAlertAsync("Errore", objRisposta.Errore.Messaggio);
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - PrenotaEvento: {ex.Message}");
                }
            }
            finally
            {
                if (objRisposta.Errore.Numero != "401") await GoBack_ToMainMenu_("StudentEventi");
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> DisdiciEvento_(EventDayM? eventDay)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (Studente.SelectedEvento.IsMultiDay) { dataPool.Studente.SelectedEvento.DataPrenotazione = Studente.SelectedEvento.DataPrenotazione = eventDay.DataGiornata; }
                else { dataPool.Studente.SelectedEvento.DataPrenotazione = Studente.SelectedEvento.DataPrenotazione = Studente.SelectedEvento.Data; }


                bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Sei sicuro di voler procedere con l'eliminazione della prenotazione?", "Sì", "No");

                if (!confirmDelete)
                {
                    return objRisposta;
                }

                objRisposta = await dataPool.CancellaPrenotazione();
                if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                Studente.SelectedEvento.IsBooked = false;
                if (Studente.SelectedEvento.IsMultiDay)
                {
                    eventDay.IsBooked = false;
                    eventDay.CanBook = true;
                } 

                await pucPopupService.ShowAlertAsync("Disdetta effettuata", "La disdetta dell'evento è stata effettuata con successo.");
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - DisdiciEvento: {ex.Message}");
                }

            }
            finally
            {
                if (objRisposta.Errore.Numero == null || objRisposta.Errore.Numero != "401") await GoBack_ToMainMenu_("StudentEventi");
            }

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
                                await pucPopupService.ShowAlertAsync("Errore", "Impossibile generare nuovo QR Code. Riavvia l'App");
                            }
                        });
                    }

                }, null, 1000, 1000);
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - StartTimer: {ex.Message}");
                }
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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - GetTokenJWT: {ex.Message}");
                }
            }

            return objRisposta;
        }


        #endregion

        #region Maps

        [RelayCommand]
        public async Task<Risposta> GetUserLocationAsync()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location == null)
                {
                    location = await Geolocation.GetLocationAsync(new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.Medium,
                        Timeout = TimeSpan.FromSeconds(10)
                    });
                }

                if (location != null)
                {
                    objRisposta.Esito = true;

                    Studente.Latitudine = location.Latitude.ToString();
                    Studente.Longitudine = location.Longitude.ToString();

                    Studente.Posizione = new Position(location.Latitude, location.Longitude);
                    Studente.PosizioneCamera = CameraUpdateFactory.NewPositionZoom(Studente.Posizione, 15);
                }
                else
                {
                    Studente.Latitudine = "42.8530";
                    Studente.Longitudine = "13.5760";

                    Studente.Posizione = new Position(42.8530, 13.5760);
                    Studente.PosizioneCamera = CameraUpdateFactory.NewPositionZoom(Studente.Posizione, 15);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - GetUserLocationAsync: {ex.Message}");
                }
            }

            return objRisposta;
        }

        public async Task<Risposta> LoadAttivitàInMaps(string lat, string lon, double raggio)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.LoadAttivitàFromPosition(lat, lon, raggio);
                if (objRisposta.Esito)
                {
                    Studente.AttivitàList = dataPool.Studente.AttivitàList;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - LoadAttivitàInMaps: {ex.Message}");
                }
            }

            return objRisposta;
        }

        public async Task<Risposta> LoadEventiInMaps(string lat, string lon, double raggio)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.LoadEventiFromPosition(lat, lon, raggio);
                if (objRisposta.Esito)
                {
                    Studente.EventsList = dataPool.Studente.EventsList;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - LoadEventiInMaps: {ex.Message}");
                }
            }

            return objRisposta;
        }

        public void BuildPins()
        {
            if (Studente.PinsList == null)
                Studente.PinsList = new ObservableCollection<Pin>();
            else
                Studente.PinsList.Clear();

            foreach (var a in Studente.AttivitàList)
            {
                if (a.Latitudine is null || a.Longitudine is null) continue;

                var pin = new Pin
                {
                    Type = PinType.Place,
                    Tag = new MapPinTag { Category = PinCategory.Attivita, Id = a.IdInsegna },
                    Label = a.NomeInsegna,
                    Address = a.Descrizione,
                    Position = new Position(a.Latitudine!.Value, a.Longitudine!.Value),
                    Icon = BitmapDescriptorFactory.DefaultMarker(Colors.Red)
                };

                Studente.PinsList.Add(pin);
            }

            foreach (var e in Studente.EventsList)
            {
                if (e.Latitudine is null || e.Longitudine is null) continue;

                var pin = new Pin
                {
                    Type = PinType.Place,
                    Tag = new MapPinTag { Category = PinCategory.Evento, Id = e.IdEvento },
                    Label = e.Titolo,
                    Address = e.Descrizione,
                    Position = new Position(e.Latitudine!.Value, e.Longitudine!.Value),
                    Icon = BitmapDescriptorFactory.DefaultMarker(Colors.Blue)
                };

                Studente.PinsList.Add(pin);
            }
        }

        public async Task<Risposta> CameraMoved(string newLat, string newLon)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (Studente.Latitudine == "0" && Studente.Longitudine == "0" || string.IsNullOrEmpty(Studente.Latitudine) || string.IsNullOrEmpty(Studente.Longitudine))
                    return objRisposta;

                double distanza = CalcolaDistanza(Studente.Latitudine, Studente.Longitudine, newLat, newLon);

                if (distanza > SettingsM.AggiornamentoSogliaMetri)
                {
                    Studente.Latitudine = newLat;
                    Studente.Longitudine = newLon;

                    objRisposta = await LoadAttivitàInMaps(Studente.Latitudine, Studente.Longitudine, SettingsM.DefaultRadius);
                    if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                    objRisposta = await LoadEventiInMaps(Studente.Latitudine, Studente.Longitudine, SettingsM.DefaultRadius);
                    if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                    BuildPins();

                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - CameraMoved: {ex.Message}");
                }
            }
            return objRisposta;
        }

        public static double CalcolaDistanza(string lat1Str, string lon1Str, string lat2Str, string lon2Str)
        {
            if (!double.TryParse(lat1Str, out double lat1) ||
                !double.TryParse(lon1Str, out double lon1) ||
                !double.TryParse(lat2Str, out double lat2) ||
                !double.TryParse(lon2Str, out double lon2))
            {
                return 0;
            }

            const double R = 6371000;

            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        public async Task<Risposta> ShowInfoView(Pin pin)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (pin.Tag is not MapPinTag tagPayload)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Pin non riconosciuto.");
                    return objRisposta;
                }

                switch (tagPayload.Category)
                {
                    case PinCategory.Attivita:
                        {
                            var att = Studente.AttivitàList.FirstOrDefault(a => a.IdInsegna == tagPayload.Id);

                            if (att is null) break;

                            Studente.InfoWindowAttività = att;
                            Studente.InfoWindowAttività.IsWebSiteIconVisible = !string.IsNullOrEmpty(att.SitoWeb);
                            Studente.InfoWindowAttività.IsPhoneIconVisible = !string.IsNullOrEmpty(att.Telefono);
                            Studente.InfoWindowAttività.IsWhatsappIconVisible = !string.IsNullOrEmpty(att.WhatsApp);
                            Studente.InfoWindowAttività.IsInstagramIconVisible = !string.IsNullOrEmpty(att.Instagram);
                            Studente.InfoWindowAttività.IsFacebookIconVisible = !string.IsNullOrEmpty(att.Facebook);

                            await navigation.ShowBottomSheetAsync<StudentInfoWindowBottomSheet>();
                            break;
                        }

                    case PinCategory.Evento:
                        {
                            var ev = Studente.EventsList.FirstOrDefault(e => e.IdEvento == tagPayload.Id);

                            if (ev is null) break;

                            Studente.InfoWindowEvento = ev;

                            if (Studente.InfoWindowEvento.Orario == null)
                            {
                                Studente.InfoWindowEvento.IsSingleDay = false;
                                Studente.InfoWindowEvento.IsMultiDay = true;
                            }
                            else if (Studente.InfoWindowEvento.DataFine == null)
                            {
                                Studente.InfoWindowEvento.IsSingleDay = true;
                                Studente.InfoWindowEvento.IsMultiDay = false;
                            }

                            //if (!string.IsNullOrEmpty(Studente.SelectedEvento.TotalSeats) && int.Parse(Studente.SelectedEvento.TotalSeats) > 0) Studente.SelectedEvento.HasLimitedSeats = true;
                            //else Studente.SelectedEvento.HasLimitedSeats = false;

                            await navigation.ShowBottomSheetAsync<StudentEventInfoWindowBottomSheet>();
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;

                await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - ShowInfoView: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
            return objRisposta;
        }

        [RelayCommand]
        public void OpenInMapsIW_()
        {
            if (IsFotoListLoading) return;
            mapOpener.OpenAsync(Studente.InfoWindowAttività.Latitudine, Studente.InfoWindowAttività.Longitudine, Studente.InfoWindowAttività.NomeInsegna);
        }

        [RelayCommand]
        public void OpenEventoInMapsIW_()
        {
            mapOpener.OpenAsync(Studente.InfoWindowEvento.Latitudine, Studente.InfoWindowEvento.Longitudine, Studente.InfoWindowEvento.Titolo);
        }

        [RelayCommand]
        private async Task ApriLinkIW_(string social)
        {
            try
            {
                if (IsFotoListLoading) return;

                IsLoading = true;

                string? url = social switch
                {
                    "WebSite" => Studente.InfoWindowAttività?.SitoWeb,
                    "Instagram" => Studente.InfoWindowAttività?.Instagram,
                    "Facebook" => Studente.InfoWindowAttività?.Facebook,
                    _ => null
                };

                if (string.IsNullOrWhiteSpace(url)) return;

                if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    url = $"https://{url}";

                await Launcher.Default.OpenAsync(new Uri(url));
            }
            finally { IsLoading = false; }
        }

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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - AcceptInformativa_: {ex.Message}");
                }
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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - PreferenzaTapped_: {ex.Message}");
                }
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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SVM - ModifyProfile: {ex.Message}");
                }
            }
            finally
            {
                IsLoading = false;
            }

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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - Logout: {ex.Message}");
                }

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

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                    return objRisposta;
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SVM - DeleteAccount: {ex.Message}");
                }

                return objRisposta;
            }
        }

        #endregion
    }
}
