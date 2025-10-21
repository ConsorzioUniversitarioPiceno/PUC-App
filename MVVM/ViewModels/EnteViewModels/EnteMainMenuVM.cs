using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
using PUC.MVVM.Views.Ente.EnteMainMenu;
using PUC.MVVM.Views.SharedView;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.EnteViewModels
{
    public partial class EnteMainMenuVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;
        private readonly IPlacesService placesService;

        [ObservableProperty]
        private ContentView _currentPage;

        [ObservableProperty]
        private EnteM _ente;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _isQrCodeDetecting = true;

        [ObservableProperty]
        private bool _isQrCodeProcessing = false;


        #region IconColor

        [ObservableProperty]
        private string _homeIconColor;

        [ObservableProperty]
        private string _eventiIconColor;

        [ObservableProperty]
        private string _notificheIconColor;

        [ObservableProperty]
        private string _statisticheIconColor;

        #endregion

        #region EventiProp

        [ObservableProperty]
        private string? _chiaveEvento = string.Empty;
        [ObservableProperty]
        private string? _chiaveEventoOld;
        [ObservableProperty]
        private int _currentEventiPage = 0;
        [ObservableProperty]
        private int _pageSizeEventi = SettingsM.PageSizeEventiList;
        [ObservableProperty]
        private bool _isEventiLoading;
        [ObservableProperty]
        private bool _hasMoreEventi = true;

        [ObservableProperty]
        private string _percentageBgColor = "#D3D3D3";
        [ObservableProperty]
        private string _euroBgColor = "#D3D3D3";
        [ObservableProperty]
        private string _prezzoBgColor = "#D3D3D3";

        #region Place Autocomplete AddPage

        [ObservableProperty]
        private string _locationSearchAPText = "";

        [ObservableProperty]
        private List<PlacePrediction> _locationSuggestionsAP = new();

        [ObservableProperty]
        private bool _isLocationSuggestionsAPVisible = false;

        [ObservableProperty]
        private bool _canSearchAPLocation;

        [ObservableProperty]
        private bool _xMarkAPVisible;

        [ObservableProperty]
        private bool _isLocationSelected;

        #endregion

        #region Place Autocomplete ModifyPage

        [ObservableProperty]
        private string _locationSearchMPText = "";

        [ObservableProperty]
        private List<PlacePrediction> _locationSuggestionsMP = new();

        [ObservableProperty]
        private bool _isLocationSuggestionsMPVisible = false;

        [ObservableProperty]
        private bool _canSearchMPLocation;

        [ObservableProperty]
        private bool _xMarkMPVisible;

        #endregion

        #endregion

        #region NotificheProp

        [ObservableProperty]
        private string? _chiaveNotifica = string.Empty;
        [ObservableProperty]
        private string? _chiaveNotificaOld;
        [ObservableProperty]
        private int _currentNotifichePage = 0;
        [ObservableProperty]
        private int _pageSizeNotifiche = SettingsM.PageSizeOfferteList;
        [ObservableProperty]
        private bool _isNotificheLoading;
        [ObservableProperty]
        private bool _hasMoreNotifiche = true;

        #endregion

        #region PWD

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

        public EnteMainMenuVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService, IPlacesService cPlacesService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;
            placesService = cPlacesService;

            Ente = dataPool.Ente;

            CanSearchAPLocation = true;
            CanSearchMPLocation = true;
        }

        [RelayCommand] public async Task GoBack_() { await navigation.GoBack(); }

        [RelayCommand]
        public async Task GoBack_ToMainMenu_(string pageName)
        {
            dataPool.Ente.MainMenuPage = pageName;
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
                    pageName = dataPool.Ente.MainMenuPage;

                    if (string.IsNullOrWhiteSpace(pageName))
                    {
                        pageName = "EnteHome";
                    }
                }

                HomeIconColor = EventiIconColor = NotificheIconColor = StatisticheIconColor = "#999999";

                switch (pageName)
                {
                    case "EnteHome":

                        HomeIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteHomePage>();

                        break;

                    case "EnteEventi":

                        Ente.NewEvento = new EventoM();
                        CurrentEventiPage = 0;
                        ChiaveEvento = string.Empty;
                        ChiaveEventoOld = null;
                        HasMoreEventi = true;
                        Ente.EventiList = new ObservableCollection<EventoM>();

                        objRisposta = await LoadEventi_();

                        if (!objRisposta.Esito)
                        {
                            throw new Exception(objRisposta.Errore.Messaggio);
                        }

                        EventiIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteEventiPage>();
                        break;

                    case "EnteQRCode":

                        CurrentPage = navigation.GetPageAsync<EnteQRCodePage>();
                        break;

                    case "EnteNotifiche":

                        Ente.NewNotifica = new NotificaM();
                        CurrentNotifichePage = 0;
                        ChiaveNotifica = string.Empty;
                        ChiaveNotificaOld = null;
                        HasMoreNotifiche = true;
                        Ente.NotificheList = new ObservableCollection<NotificaM>();

                        objRisposta = await LoadNotifiche_();

                        if (!objRisposta.Esito)
                        {
                            throw new Exception(objRisposta.Errore.Messaggio);
                        }

                        NotificheIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteNotifichePage>();
                        break;

                    case "EnteStatistiche":

                        StatisticheIconColor = "#BBAA80";
                        CurrentPage = navigation.GetPageAsync<EnteStatistichePage>();
                        break;
                }

                IsLoading = false;

            }
            catch (Exception ex)
            {
                IsLoading = false;

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - Navigate: {ex.Message}");
                }
            }
            return objRisposta;
        }

        #region Eventi

        #region ListaEventi

        [RelayCommand]
        public async Task ResetChiave_()
        {
            ChiaveEvento = string.Empty;
            await LoadEventi_();
        }

        [RelayCommand]
        public async Task<Risposta> LoadEventi_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (ChiaveEventoOld == null || ChiaveEvento.Trim() != ChiaveEventoOld.Trim())
                {
                    CurrentEventiPage = 0;
                    HasMoreEventi = true;
                    ChiaveEventoOld = ChiaveEvento;
                    Ente.EventiList = new ObservableCollection<EventoM>();
                }

                if (IsEventiLoading || !HasMoreEventi) return new Risposta();

                IsEventiLoading = true;

                if (string.IsNullOrEmpty(ChiaveEvento))
                {
                    objRisposta = await dataPool.LoadEventi(CurrentEventiPage, PageSizeEventi, "", "");
                }
                else
                {
                    ChiaveEvento = ChiaveEvento.Trim();

                    if (ChiaveEvento.Length < 4)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La chiave di ricerca deve contenere almeno 4 caratteri.");
                        return objRisposta;
                    }

                    objRisposta = await dataPool.LoadEventi(CurrentEventiPage, PageSizeEventi, ChiaveEvento, "dataCreazione,desc");
                }

                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<EventoM>;

                    if (loadedItems == null || loadedItems.Count < PageSizeEventi)
                    {
                        HasMoreEventi = false;
                    }
                    else
                    {
                        CurrentEventiPage++;
                    }

                    Ente.EventiList = dataPool.Ente.EventiList;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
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
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - LoadEventi_: {ex.Message}");
                }
            }
            finally
            {
                IsEventiLoading = false;
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task GoTo_AddEvento_() { await navigation.NavigateToPage<EnteAddEventoPage>(); }

        [RelayCommand]
        public async Task SelectEvento_(EventoM selectedEvento)
        {

            dataPool.Ente.SelectedEvento = Ente.SelectedEvento = selectedEvento;

            await navigation.NavigateToPage<EnteEventoDetailPage>();
        }

        #endregion

        #region Add/ModEvento

        public void InitilizeAddEvento()
        {
            Ente.NewEvento = new();
        }

        public async Task<Risposta> InitializeModEvento()
        {
            Risposta objRisposta = new Risposta();
            IsLoading = true;
            try
            {
                objRisposta = await dataPool.GetDetailEvento();

                if (objRisposta.Esito)
                {
                    Ente.SelectedEvento = dataPool.Ente.SelectedEvento;

                    if (Ente.SelectedEvento.DataFine == null)
                    {

                        Ente.SelectedEvento.IsSingleDay = true;
                        Ente.SelectedEvento.IsMultiDay = false;
                    }
                    else
                    {

                        Ente.SelectedEvento.IsSingleDay = false;
                        Ente.SelectedEvento.IsMultiDay = true;

                        Ente.SelectedEvento.IsNewChiusuraModDateEnabled = false;
                        Ente.SelectedEvento.NewChiusura = DateTime.Today;
                    }

                    if (int.TryParse(Ente.SelectedEvento.TotalSeats, out int valore) && valore > 0) Ente.SelectedEvento.HasLimitedSeats = true;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - InitilizeModEvento: {ex.Message}");
            }
            finally { IsLoading = false; }

            return objRisposta;
        }

        #region Place Autocomplete AddPage

        partial void OnLocationSearchAPTextChanged(string value)
        {
            Task.Run(async () =>
            {
                if (!CanSearchAPLocation) return;

                if (value.Length > 0) XMarkAPVisible = true;
                else XMarkAPVisible = false;

                await Task.Delay(300);
                if (LocationSearchAPText == value)
                {
                    await SearchAPLocationAsync();
                }
            });
        }

        [RelayCommand]
        public void ResetChiaveAP_()
        {
            LocationSearchAPText = string.Empty;
        }

        [RelayCommand]
        private void HideSuggestionsAP()
        {
            IsLocationSuggestionsAPVisible = false;
            LocationSuggestionsAP.Clear();
        }

        [RelayCommand]
        private async Task SearchAPLocationAsync()
        {

            if (string.IsNullOrWhiteSpace(LocationSearchAPText) || LocationSearchAPText.Length < 3)
            {
                LocationSuggestionsAP.Clear();
                IsLocationSuggestionsAPVisible = false;
                return;
            }

            try
            {
                var suggestions = await placesService.GetPlacePredictionsAsync("Ascoli Piceno," + LocationSearchAPText);
                LocationSuggestionsAP = suggestions;
                IsLocationSuggestionsAPVisible = suggestions.Any();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore ricerca indirizzi:", ex.Message);

            }
        }

        [RelayCommand]
        private async Task SelectLocationAPAsync(PlacePrediction selectedPrediction)
        {
            if (selectedPrediction == null) return;

            try
            {
                CanSearchAPLocation = false;
                // Ottieni dettagli completi dell'indirizzo
                var placeDetails = await placesService.GetPlaceDetailsAsync(selectedPrediction.PlaceId);

                if (placeDetails != null)
                {
                    PlaceDetails details = placeDetails;

                    LocationSearchAPText = details.FormattedAddress;

                    Ente.NewEvento.Location = details.FormattedAddress;
                    Ente.NewEvento.Latitudine = details.Geometry.Location.Lat;
                    Ente.NewEvento.Longitudine = details.Geometry.Location.Lng;

                    IsLocationSelected = true;
                }
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore selezione location:", ex.Message);
            }
            finally
            {
                IsLocationSuggestionsAPVisible = false;
                LocationSuggestionsAP.Clear();
                CanSearchAPLocation = true;
            }
        }

        #endregion

        #region Place Autocomplete ModPage

        partial void OnLocationSearchMPTextChanged(string value)
        {
            // Trigger della ricerca con debounce
            Task.Run(async () =>
            {
                if (!CanSearchMPLocation) return;

                if (value.Length > 0) XMarkMPVisible = true;
                else XMarkMPVisible = false;

                await Task.Delay(300); // Attendi 300ms prima di cercare
                if (LocationSearchMPText == value) // Controlla se il testo è ancora lo stesso
                {
                    await SearchMPLocationAsync();
                }
            });
        }

        [RelayCommand]
        public void ResetChiaveMP_()
        {
            LocationSearchMPText = string.Empty;
        }

        [RelayCommand]
        private void HideSuggestionsMP()
        {
            IsLocationSuggestionsMPVisible = false;
            LocationSuggestionsMP.Clear();
        }

        [RelayCommand]
        private async Task SearchMPLocationAsync()
        {

            if (string.IsNullOrWhiteSpace(LocationSearchMPText) || LocationSearchMPText.Length < 3)
            {
                LocationSuggestionsMP.Clear();
                IsLocationSuggestionsMPVisible = false;
                return;
            }

            try
            {
                var suggestions = await placesService.GetPlacePredictionsAsync("Ascoli Piceno," + LocationSearchMPText);
                LocationSuggestionsMP = suggestions;
                IsLocationSuggestionsMPVisible = suggestions.Any();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore ricerca indirizzi:", ex.Message);

            }
        }

        [RelayCommand]
        private async Task SelectLocationMPAsync(PlacePrediction selectedPrediction)
        {
            if (selectedPrediction == null) return;

            try
            {
                CanSearchMPLocation = false;
                // Ottieni dettagli completi dell'indirizzo
                var placeDetails = await placesService.GetPlaceDetailsAsync(selectedPrediction.PlaceId);

                if (placeDetails != null)
                {
                    PlaceDetails details = placeDetails;

                    LocationSearchMPText = details.FormattedAddress;

                    Ente.SelectedEvento.Location = details.FormattedAddress;
                    Ente.SelectedEvento.Latitudine = details.Geometry.Location.Lat;
                    Ente.SelectedEvento.Longitudine = details.Geometry.Location.Lng;
                }
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore selezione location:", ex.Message);
            }
            finally
            {
                IsLocationSuggestionsMPVisible = false;
                LocationSuggestionsMP.Clear();
                CanSearchMPLocation = true;
            }
        }

        #endregion

        [RelayCommand]
        public void SingleDay_(string placeHolder)
        {
            switch (placeHolder)
            {
                case "Add":

                    if (!Ente.NewEvento.IsSingleDay)
                    {
                        Ente.NewEvento.IsSingleDay = true;
                        Ente.NewEvento.IsMultiDay = false;

                        Ente.NewEvento.Data = DateTime.Today.AddDays(1);
                        Ente.NewEvento.Orario = TimeSpan.FromHours(12);
                        
                        Ente.NewEvento.Chiusure?.Clear();
                    }
                    break;

                case "Modify":

                    if (!Ente.SelectedEvento.IsSingleDay)
                    {
                        Ente.SelectedEvento.IsSingleDay = true;
                        Ente.SelectedEvento.IsMultiDay = false;

                        Ente.SelectedEvento.Data = DateTime.Today.AddDays(1);
                        Ente.SelectedEvento.Orario = TimeSpan.FromHours(12);

                        Ente.SelectedEvento.Chiusure?.Clear();
                    }
                    break;
            }

        }

        [RelayCommand]
        public void MultiDay_(string placeHolder)
        {
            switch (placeHolder)
            {
                case "Add":

                    if (!Ente.NewEvento.IsMultiDay)
                    {
                        Ente.NewEvento.IsMultiDay = true;
                        Ente.NewEvento.IsSingleDay = false;

                        Ente.NewEvento.Data = DateTime.Today.AddDays(1);
                        Ente.NewEvento.DataFine = DateTime.Today.AddDays(8);

                        Ente.NewEvento.IsNewChiusuraAddDateEnabled = false;
                        Ente.NewEvento.Chiusure = [];
                        Ente.NewEvento.NewChiusura = DateTime.Today;
                    }

                    break;

                case "Modify":

                    if (!Ente.SelectedEvento.IsMultiDay)
                    {
                        Ente.SelectedEvento.IsMultiDay = true;
                        Ente.SelectedEvento.IsSingleDay = false;

                        Ente.SelectedEvento.Data = DateTime.Today.AddDays(1);
                        Ente.SelectedEvento.DataFine = DateTime.Today.AddDays(8);

                        Ente.SelectedEvento.IsNewChiusuraModDateEnabled = false;
                        Ente.SelectedEvento.Chiusure = [];
                        Ente.SelectedEvento.NewChiusura = DateTime.Today;
                    }

                    break;
            }
        }

        [RelayCommand]
        public async Task AddChiusura_(string placeHolder)
        {
            switch (placeHolder)
            {
                case "Add":

                    if (Ente.NewEvento.NewChiusura <= Ente.NewEvento.Data.Date || Ente.NewEvento.NewChiusura >= Ente.NewEvento.DataFine)
                    {
                        await pucPopupService.ShowAlertAsync("Attenzione", "La data da escludere deve essere compresa e non coincidente con le date di inizio e fine dell'evento");
                        return;
                    }

                    if (Ente.NewEvento.Chiusure.Any(x => x.Date == Ente.NewEvento.NewChiusura))
                    {
                        await pucPopupService.ShowAlertAsync("Attenzione", "La data selezionata è già esclusa");
                        return;
                    }

                    Ente.NewEvento.Chiusure.Add(Ente.NewEvento.NewChiusura);
                    
                    var ordAdd = Ente.NewEvento.Chiusure.OrderBy(d => d).ToList();

                    Ente.NewEvento.Chiusure.Clear();

                    foreach (var d in ordAdd) Ente.NewEvento.Chiusure.Add(d);

                    break;

                case "Modify":

                    if (Ente.SelectedEvento.NewChiusura <= Ente.SelectedEvento.Data.Date || Ente.SelectedEvento.NewChiusura >= Ente.SelectedEvento.DataFine)
                    {
                        await pucPopupService.ShowAlertAsync("Attenzione", "La data da escludere deve essere compresa e non coincidente con le date di inizio e fine dell'evento");
                        return;
                    }

                    if (Ente.SelectedEvento.Chiusure.Any(x => x.Date == Ente.SelectedEvento.NewChiusura))
                    {
                        await pucPopupService.ShowAlertAsync("Attenzione", "La data selezionata è già esclusa");
                        return;
                    }

                    Ente.SelectedEvento.Chiusure.Add(Ente.SelectedEvento.NewChiusura);

                    var ordMod = Ente.SelectedEvento.Chiusure.OrderBy(d => d).ToList();

                    Ente.SelectedEvento.Chiusure.Clear();

                    foreach (var d in ordMod) Ente.SelectedEvento.Chiusure.Add(d);

                    break;
            }
        }

        [RelayCommand]
        public async Task RemoveChiusuraAdd_(DateTime d)
        {
            if (Ente.NewEvento.Chiusure != null && Ente.NewEvento.Chiusure.Contains(d))
            {
                Ente.NewEvento.Chiusure.Remove(d);
            }
            else
            {
                await pucPopupService.ShowAlertAsync("Errore", "Data non trovata nella lista");
            }
        }

        [RelayCommand]
        public async Task RemoveChiusuraMod_(DateTime d)
        {
            if (Ente.SelectedEvento.Chiusure != null && Ente.SelectedEvento.Chiusure.Contains(d))
            {
                Ente.SelectedEvento.Chiusure.Remove(d);
            }
            else
            {
                await pucPopupService.ShowAlertAsync("Errore", "Data non trovata nella lista");
            }
        }

        [RelayCommand]
        public async Task<Risposta> UploadFoto_(string placeHolder)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                switch (placeHolder)
                {
                    case "Add":

                        if (Ente.NewEvento.Foto != null)
                        {
                            // Mostra un messaggio di avviso
                            bool replaceLogo = await pucPopupService.ShowConfirmationAsync("Sostituire Foto", "Se selezioni una nuova foto, la vecchia verrà sostituita. Vuoi continuare?");
                            if (!replaceLogo)
                            {
                                objRisposta.Esito = false;
                                return objRisposta;
                            }
                        }

                        var status = await Permissions.RequestAsync<Permissions.Photos>();
                        if (status != PermissionStatus.Granted)
                        {
                            bool openSettings = await pucPopupService.ShowConfirmationAsync("Permessi", "È necessario concedere i permessi per inserire delle foto. Vuoi aprire le Impostazioni e modificarlo?");
                            if (openSettings) AppInfo.ShowSettingsUI();

                            objRisposta.Esito = false;
                            return objRisposta;
                        }

                        var photo = await MediaPicker.Default.PickPhotoAsync();
                        if (photo != null)
                        {
                            string base64String = await Base64Converter.ConvertToBase64(photo);

                            // Crea un nuovo oggetto MediaM per il logo
                            var media = new MediaM
                            {
                                ImageFile = ImageSource.FromFile(photo.FullPath),
                                Base64String = base64String
                            };

                            Ente.NewEvento.Foto = media;
                            objRisposta.Esito = true;
                        }
                        else
                        {
                            objRisposta.Esito = false;
                            await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                        }

                        break;

                    case "Modify":

                        if (Ente.SelectedEvento.Foto != null)
                        {
                            // Mostra un messaggio di avviso
                            bool replaceLogo = await pucPopupService.ShowConfirmationAsync("Sostituire Foto", "Se selezioni una nuova foto, la vecchia verrà sostituita. Vuoi continuare?");
                            if (!replaceLogo)
                            {
                                objRisposta.Esito = false;
                                return objRisposta;
                            }
                        }

                        var status2 = await Permissions.RequestAsync<Permissions.Photos>();
                        if (status2 != PermissionStatus.Granted)
                        {
                            bool openSettings = await pucPopupService.ShowConfirmationAsync("Permessi", "È necessario concedere i permessi per inserire delle foto. Vuoi aprire le Impostazioni e modificarlo?");
                            if (openSettings) AppInfo.ShowSettingsUI();

                            objRisposta.Esito = false;
                            return objRisposta;
                        }

                        var photo2 = await MediaPicker.Default.PickPhotoAsync();
                        if (photo2 != null)
                        {
                            string base64String = await Base64Converter.ConvertToBase64(photo2);

                            // Crea un nuovo oggetto MediaM per il logo
                            var media = new MediaM
                            {
                                ImageFile = ImageSource.FromFile(photo2.FullPath),
                                Base64String = base64String
                            };

                            Ente.SelectedEvento.Foto = media;
                            objRisposta.Esito = true;
                        }
                        else
                        {
                            objRisposta.Esito = false;
                            await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"EnteMainMenuVM - UploadFoto: {ex.Message}");
            }
            return objRisposta;
        }

        [RelayCommand]
        public void LimitedSeats_(string placeHolder)
        {
            switch (placeHolder)
            {
                case "Add":

                    Ente.NewEvento.HasLimitedSeats = !Ente.NewEvento.HasLimitedSeats;

                    if (!Ente.NewEvento.HasLimitedSeats)
                    {
                        Ente.NewEvento.TotalSeats = "0";
                    }

                    break;

                case "Modify":

                    Ente.SelectedEvento.HasLimitedSeats = !Ente.SelectedEvento.HasLimitedSeats;

                    if (!Ente.SelectedEvento.HasLimitedSeats)
                    {
                        Ente.SelectedEvento.TotalSeats = "0";
                    }

                    break;
            }

        }

        [RelayCommand]
        public void SendNotifica_()
        {
            Ente.NewEvento.SendNotifica = !Ente.NewEvento.SendNotifica;
        }

        [RelayCommand]
        public void ChangeTipoEvento_(string tipoEvento)
        {
            switch (tipoEvento)
            {
                case "PercentualeAdd":

                    Ente.NewEvento.IsPaid = true;
                    Ente.NewEvento.IsPercentage = true;
                    Ente.NewEvento.IsEuro = false;
                    Ente.NewEvento.IsOmaggio = false;

                    Ente.NewEvento.ScontoEuro = null;

                    PrezzoBgColor = "#F9F9F9";
                    PercentageBgColor = "#F9F9F9";
                    EuroBgColor = "#D3D3D3";

                    break;

                case "EuroAdd":

                    Ente.NewEvento.IsPaid = true;
                    Ente.NewEvento.IsPercentage = false;
                    Ente.NewEvento.IsEuro = true;
                    Ente.NewEvento.IsOmaggio = false;

                    Ente.NewEvento.ScontoPercentuale = null;

                    PrezzoBgColor = "#F9F9F9";
                    EuroBgColor = "#F9F9F9";
                    PercentageBgColor = "#D3D3D3";
                    break;

                case "OmaggioAdd":

                    Ente.NewEvento.IsPaid = false;
                    Ente.NewEvento.IsPercentage = false;
                    Ente.NewEvento.IsEuro = false;
                    Ente.NewEvento.IsOmaggio = true;

                    Ente.NewEvento.PrezzoEvento = null;
                    Ente.NewEvento.ScontoEuro = null;
                    Ente.NewEvento.ScontoPercentuale = null;

                    PrezzoBgColor = "#D3D3D3";
                    EuroBgColor = "#D3D3D3";
                    PercentageBgColor = "#D3D3D3";
                    break;

                case "PercentualeMod":

                    Ente.NewEvento.IsPaid = true;
                    Ente.SelectedEvento.IsPercentage = true;
                    Ente.SelectedEvento.IsEuro = false;
                    Ente.SelectedEvento.IsOmaggio = false;

                    Ente.SelectedEvento.ScontoEuro = null;

                    PrezzoBgColor = "#F9F9F9";
                    PercentageBgColor = "#F9F9F9";
                    EuroBgColor = "#D3D3D3";

                    break;

                case "EuroMod":

                    Ente.NewEvento.IsPaid = true;
                    Ente.SelectedEvento.IsPercentage = false;
                    Ente.SelectedEvento.IsEuro = true;
                    Ente.SelectedEvento.IsOmaggio = false;

                    Ente.SelectedEvento.ScontoPercentuale = null;

                    PrezzoBgColor = "#F9F9F9";
                    EuroBgColor = "#F9F9F9";
                    PercentageBgColor = "#D3D3D3";
                    break;

                case "OmaggioMod":

                    Ente.NewEvento.IsPaid = false;
                    Ente.SelectedEvento.IsPercentage = false;
                    Ente.SelectedEvento.IsEuro = false;
                    Ente.SelectedEvento.IsOmaggio = true;

                    Ente.NewEvento.PrezzoEvento = null;
                    Ente.SelectedEvento.ScontoEuro = null;
                    Ente.SelectedEvento.ScontoPercentuale = null;

                    PrezzoBgColor = "#D3D3D3";
                    EuroBgColor = "#D3D3D3";
                    PercentageBgColor = "#D3D3D3";
                    break;
            }
        }

        [RelayCommand]
        public async Task<Risposta> AddEvento_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;
                if (string.IsNullOrWhiteSpace(Ente.NewEvento.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un titolo per l'evento");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Ente.NewEvento.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per l'evento");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Ente.NewEvento.Location))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una location per l'evento");
                    return objRisposta;
                }

                if (!Ente.NewEvento.IsSingleDay && !Ente.NewEvento.IsMultiDay)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una durata per l'evento");
                    return objRisposta;
                }

                if (Ente.NewEvento.Data < DateTime.Today)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La data di inizio non può essere precedente a oggi.");
                    return objRisposta;
                }
                else if (Ente.NewEvento.Data > DateTime.Today.AddDays(90))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La data di inizio è troppo lontana");
                    return objRisposta;
                }

                if (Ente.NewEvento.DataFine <= Ente.NewEvento.Data)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La data di fine deve essere successiva alla data di inizio.");
                    return objRisposta;
                }

                dataPool.Ente.NewEvento = Ente.NewEvento;

                objRisposta = await dataPool.AddEvento();

                if (objRisposta.Esito)
                {

                    dataPool.Ente.MainMenuPage = "EnteEventi";
                    await navigation.NavigateToPage<EnteMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Evento aggiunto con successo");
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {

                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - AddEvento_: {ex.Message}");
                }
            }
            finally { IsLoading = false; }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> ModifyEvento_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(Ente.SelectedEvento.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un nome per l'evento");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Ente.SelectedEvento.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per l'evento");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Ente.SelectedEvento.Location))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una location per l'evento");
                    return objRisposta;
                }

                if (Ente.SelectedEvento.Data > DateTime.Today.AddDays(90))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La data di inizio è troppo lontana");
                    return objRisposta;
                }

                if (Ente.SelectedEvento.DataFine <= Ente.SelectedEvento.Data && Ente.SelectedEvento.IsMultiDay)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "La data di fine deve essere successiva alla data di inizio.");
                    return objRisposta;
                }

                dataPool.Ente.SelectedEvento = Ente.SelectedEvento;

                objRisposta = await dataPool.ModifyEvento();

                if (objRisposta.Esito)
                {

                    dataPool.Ente.MainMenuPage = "EnteEventi";
                    await navigation.NavigateToPage<EnteMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Evento modificato con successo");

                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {

                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - ModifyEvento_: {ex.Message}");
                }
            }

            finally { IsLoading = false; }
            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> DeleteEvento_(EventoM deletableEvento)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                // Mostra un alert per chiedere conferma
                bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Sei sicuro di voler procedere con l'eliminazione? L'operazione non è recuperabile.", "Sì", "No");

                if (!confirmDelete)
                {
                    return objRisposta;
                }

                objRisposta = await dataPool.DeleteEvento(deletableEvento);

                if (objRisposta.Esito)
                {
                    Ente.NewEvento = new EventoM();
                    CurrentEventiPage = 0;
                    ChiaveEvento = string.Empty;
                    ChiaveEventoOld = null;
                    HasMoreEventi = true;
                    Ente.EventiList = new ObservableCollection<EventoM>();

                    objRisposta = await LoadEventi_();
                    if (!objRisposta.Esito)
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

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
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteAttivitàVM - DeleteEvento_: {ex.Message}");
                }
            }
            return objRisposta;
        }

        #endregion

        #endregion

        #region QrCode

        public async Task<Risposta> VerificaQrCodeStudente(string scannedQrCode)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                if (IsQrCodeProcessing) return objRisposta;

                IsQrCodeProcessing = true;
                IsQrCodeDetecting = false;

                objRisposta = await dataPool.VerifyQrCodeEnte(scannedQrCode);

                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    if (objRisposta.Esito)
                    {
                        await pucPopupService.ShowAlertAsync("Successo", $"QrCode valido.");
                    }
                    else if (!objRisposta.Esito && objRisposta.Errore.Numero == "404")
                    {
                        await pucPopupService.ShowAlertAsync("Errore", $"QrCode già validato.");
                    }
                    else
                    {
                        await pucPopupService.ShowAlertAsync("Errore", $"QrCode non valido.");
                    }

                    await Task.Delay(1000);
                    IsQrCodeDetecting = true;
                    IsQrCodeProcessing = false;
                });
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    if (objRisposta.Errore.Numero == "401")
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                        await navigation.NavigateToPage<LoginPage>();
                    }
                    else
                    {
                        await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - VerificaQrCodeStudente: {ex.Message}");

                        await Task.Delay(1000);
                        IsQrCodeDetecting = true;
                        IsQrCodeProcessing = false;
                    }
                });
            }

            return objRisposta;
        }

        #endregion

        #region Notifiche

        [RelayCommand]
        public async Task ResetChiaveNotifiche_()
        {
            ChiaveNotifica = string.Empty;
            await LoadNotifiche_();
        }

        [RelayCommand]
        public async Task<Risposta> LoadNotifiche_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (ChiaveNotificaOld == null || ChiaveNotifica.Trim() != ChiaveNotificaOld.Trim())
                {
                    CurrentNotifichePage = 0;
                    HasMoreNotifiche = true;
                    ChiaveNotificaOld = ChiaveNotifica;
                    Ente.NotificheList = new ObservableCollection<NotificaM>();
                }

                if (IsNotificheLoading || !HasMoreNotifiche) return new Risposta();

                IsNotificheLoading = true;

                if (string.IsNullOrEmpty(ChiaveNotifica))
                {
                    objRisposta = await dataPool.LoadNotificheEnte(CurrentNotifichePage, PageSizeNotifiche, "");
                }
                else
                {
                    ChiaveNotifica = ChiaveNotifica.Trim();

                    if (ChiaveNotifica.Length < 4)
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "La chiave di ricerca deve contenere almeno 4 caratteri.");
                        return objRisposta;
                    }

                    objRisposta = await dataPool.LoadNotificheEnte(CurrentNotifichePage, PageSizeNotifiche, ChiaveNotifica);
                }

                if (objRisposta.Esito)
                {
                    var loadedItems = objRisposta.Risultato as ObservableCollection<NotificaM>;

                    if (loadedItems == null || loadedItems.Count < PageSizeNotifiche)
                    {
                        HasMoreNotifiche = false;
                    }
                    else
                    {
                        CurrentNotifichePage++;
                    }

                    Ente.NotificheList = dataPool.Ente.NotificheList;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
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
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - LoadNotifiche_: {ex.Message}");
                }
            }
            finally
            {
                IsNotificheLoading = false;
                IsLoading = false;
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task GoTo_AddNotifica_() { await navigation.NavigateToPage<EnteAddNotificaPage>(); }

        public void InitilizeAddNotifica()
        {
            Ente.NewNotifica.DataInvio = DateTime.Today.AddDays(1);
            Ente.NewNotifica.OraInvio = new TimeSpan(12, 0, 0);
        }

        [RelayCommand]
        public async Task SelectNotifica_(NotificaM selectedNotifica)
        {
            try
            {
                dataPool.Ente.SelectedNotifica = Ente.SelectedNotifica = selectedNotifica;

                await navigation.NavigateToPage<EnteNotificaDetailPage>();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - SelectNotifica_: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task<Risposta> AddNotifica_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(Ente.NewNotifica.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un nome per la notifica");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Ente.NewNotifica.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per la notifica");
                    return objRisposta;
                }

                DateTime data = Ente.NewNotifica.DataInvio.Date;
                TimeSpan ora = Ente.NewNotifica.OraInvio;

                DateTime dataInvio = data.Add(ora);

                if (dataInvio < DateTime.Now)
                {
                    await pucPopupService.ShowAlertAsync("Data/Ora non valida",
                        "La data e l’ora di invio non possono essere anteriori a questo momento");
                    return objRisposta;
                }


                if (!DateValidator.IsSendTimeAllowed(data, ora))
                {
                    await pucPopupService.ShowAlertAsync(
                        "Orario non valido",
                        "Le notifiche possono essere inviate solo nei seguenti intervalli:\n" +
                        "• Lun-Ven: 08:00-13:00 / 15:00-21:00\n" +
                        "• Sabato: 10:00-13:00 / 16:00-19:00\n" +
                        "• Domenica: non consentite");
                    return objRisposta;
                }

                dataPool.Ente.NewNotifica = Ente.NewNotifica;

                objRisposta = await dataPool.AddNotificaEnte();

                if (objRisposta.Esito)
                {
                    dataPool.Ente.MainMenuPage = "EnteNotifiche";
                    await navigation.NavigateToPage<EnteMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Notifica aggiunta con successo");
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {

                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - AddNotifica: {ex.Message}");
                }
            }
            finally { IsLoading = false; }
            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> ModifyNotifica_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(Ente.SelectedNotifica.Titolo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci un nome per la notifica");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Ente.SelectedNotifica.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per la notifica");
                    return objRisposta;
                }

                DateTime data = Ente.SelectedNotifica.DataInvio.Date;
                TimeSpan ora = Ente.SelectedNotifica.OraInvio;

                DateTime dataInvio = data.Add(ora);

                if (dataInvio < DateTime.Now)
                {
                    await pucPopupService.ShowAlertAsync("Data/Ora non valida",
                        "La data e l’ora di invio non possono essere anteriori a questo momento");
                    return objRisposta;
                }

                if (!DateValidator.IsSendTimeAllowed(data, ora))
                {
                    await pucPopupService.ShowAlertAsync(
                        "Orario non valido",
                        "Le notifiche possono essere inviate solo nei seguenti intervalli:\n" +
                        "• Lun-Ven: 08:00-13:00 / 15:00-21:00\n" +
                        "• Sabato: 10:00-13:00 / 16:00-19:00\n" +
                        "• Domenica: non consentite");
                    return objRisposta;
                }

                dataPool.Ente.SelectedNotifica = Ente.SelectedNotifica;

                objRisposta = await dataPool.ModifyNotificaEnte();

                if (objRisposta.Esito)
                {

                    dataPool.Ente.MainMenuPage = "EnteNotifiche";
                    await navigation.NavigateToPage<EnteMainMenuPage>();

                    await pucPopupService.ShowAlertAsync("Successo", "Notifica modificata con successo");

                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                if (objRisposta.Errore.Numero == "401")
                {
                    await navigation.NavigateToPage<LoginPage>();
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - ModifyNotifica_: {ex.Message}");
                }
            }
            finally { IsLoading = false; }
            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> DeleteNotifica_(NotificaM deletableNotifica)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.DeleteNotificaEnte(deletableNotifica);

                if (objRisposta.Esito)
                {
                    Ente.NewNotifica = new NotificaM();
                    CurrentNotifichePage = 0;
                    ChiaveNotifica = string.Empty;
                    ChiaveNotificaOld = null;
                    HasMoreNotifiche = true;
                    Ente.NotificheList = new ObservableCollection<NotificaM>();

                    objRisposta = await LoadNotifiche_();

                    if (!objRisposta.Esito)
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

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
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - DeleteNotifica_ : {ex.Message}");
                }
            }
            return objRisposta;
        }

        #endregion

        #region Profile

        [RelayCommand] public async Task GoToProfile_() { await navigation.NavigateToPage<EnteProfilePage>(); }

        public async Task<Risposta> LoadEnte_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                objRisposta = await dataPool.LoadEnte();

                if (objRisposta.Esito)
                {
                    Ente = dataPool.Ente;
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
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
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - LoadEnte: {ex.Message}");
                    await GoBack_();
                }
            }
            finally { IsLoading = false; }

            return objRisposta;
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
        public async Task<Risposta> ModifyProfile_()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsLoading = true;

                var telefono = Ente.Telefono?.Trim();

                const string telefonoPattern = @"^(?:\+?39|0039)?\s*(?:0\d{2,4}|3\d{2})(?:[\s.\-]?\d){5,8}$";

                if (string.IsNullOrWhiteSpace(telefono))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Il numero di telefono è obbligatorio.");
                    return objRisposta;
                }

                if (!Regex.IsMatch(telefono, telefonoPattern))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Numero di telefono non valido.");
                    return objRisposta;
                }

                if (!string.IsNullOrWhiteSpace(Pwd1) || !string.IsNullOrWhiteSpace(Pwd2))
                {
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

                    dataPool.Ente.Password = password;
                }

                string email = Ente.EmailReferente?.Trim();
                const string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (string.IsNullOrWhiteSpace(email))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "L'email del referente è obbligatoria.");
                    return objRisposta;
                }

                if (!Regex.IsMatch(email, emailPattern))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Formato email non valido.");
                    return objRisposta;
                }

                dataPool.Ente.Telefono = telefono;
                dataPool.Ente.EmailReferente = email;

                objRisposta = await dataPool.ModifyEnte();

                if (objRisposta.Esito)
                {
                    Pwd1 = string.Empty;
                    IsPwd1Hidden = true;
                    PwdEyeSlash1 = true;
                    PwdEye1 = false;

                    Pwd2 = string.Empty;
                    IsPwd2Hidden = true;
                    PwdEyeSlash2 = true;
                    PwdEye2 = false;

                    objRisposta = await LoadEnte_();
                    if (!objRisposta.Esito) throw new Exception(objRisposta.Errore.Messaggio);

                    await pucPopupService.ShowAlertAsync("Successo", "Profilo modificato con successo.");
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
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
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - ModifyProfile: {ex.Message}");
                }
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
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - Logout: {ex.Message}");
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
                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore EnteMainMenuVM - DeleteAccount: {ex.Message}");
                }
                return objRisposta;
            }
        }

        #endregion
    }
}
