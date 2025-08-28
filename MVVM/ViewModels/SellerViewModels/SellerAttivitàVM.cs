using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NativeMedia;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.RegularExpressions;


namespace PUC.MVVM.ViewModels.SellerViewModels
{
    public partial class SellerAttivitàVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;
        private readonly IPlacesService placesService;
        private readonly IMapOpener mapOpener;

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private bool _isSpinnerActive;

        [ObservableProperty]
        private bool _isIndirizzoSelected;

        #region Categories Properties

        [ObservableProperty]
        private bool _canGetDetails;

        [ObservableProperty]
        private bool _isCategorieVisible;

        [ObservableProperty]
        private string _categorieButtonTxt = "Modifica Categoria";

        [ObservableProperty]
        private string _categoriaSelezionata;

        [ObservableProperty]
        private bool _isLoading;

        #endregion

        #region Home 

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

        #region Place Autocomplete AddPage

        [ObservableProperty]
        private string _addressSearchAPText = "";

        [ObservableProperty]
        private List<PlacePrediction> _addressSuggestionsAP = new();

        [ObservableProperty]
        private bool _isAddressSuggestionsAPVisible = false;

        [ObservableProperty]
        private bool _canSearchAPAddress;

        [ObservableProperty]
        private bool _xMarkAPVisible;

        #endregion

        #region Place Autocomplete ModifyPage

        [ObservableProperty]
        private string _addressSearchMPText = "";

        [ObservableProperty]
        private List<PlacePrediction> _addressSuggestionsMP = new();

        [ObservableProperty]
        private bool _isAddressSuggestionsMPVisible = false;

        [ObservableProperty]
        private bool _canSearchMPAddress;

        [ObservableProperty]
        private bool _xMarkMPVisible;

        #endregion

        public SellerAttivitàVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService, IPlacesService cPlacesService, IMapOpener cMapOpener)
        {
            navigation = cNavigation;
            dataPool = cDataPool;
            pucPopupService = cPucPopupService;
            placesService = cPlacesService;
            mapOpener = cMapOpener;

            Seller = dataPool.Seller;

            CanGetDetails = true;
            CanSearchAPAddress = true;
            CanSearchMPAddress = true;
        }

        [RelayCommand]
        public async Task GoBack_()
        {
            dataPool.Seller.MainMenuPage = "SellerHome";
            await navigation.GoBack();
        }

        public async Task<Risposta> Load_Categories()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                objRisposta = await dataPool.LoadCategories(false);

                if (objRisposta.Esito)
                {
                    Seller.NewAttività.Categorie = dataPool.Seller.NewAttività.Categorie;
                    Seller.SelectedAttività.Categorie = dataPool.Seller.SelectedAttività.Categorie;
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
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - LoadCategories: {ex.Message}");
                }

                return objRisposta;
            }
        }


        #region ListaAttività

        [RelayCommand] public async Task GoTo_AddAttività_() { await navigation.NavigateToPage<SellerAddAttivitàPage>(); }

        [RelayCommand]
        public async Task<Risposta> Select_Attività_(AttivitàM selectedAttività)
        {
            Risposta objRisposta = new Risposta();

            try
            {
                foreach (var attività in Seller.AttivitàList)
                {
                    attività.IsSelected = false;
                }

                selectedAttività.IsSelected = true;

                dataPool.Seller.SelectedAttività = Seller.SelectedAttività = selectedAttività;

                await SecureStorage.SetAsync("pucIdSelectedAttivita", Seller.SelectedAttività.IdInsegna);

                objRisposta.Esito = true;

            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - SelectAttività: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> Delete_Attività_(AttivitàM deletableAttività)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (deletableAttività == Seller.SelectedAttività)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Non puoi eliminare il punto vendita attivo.");
                    return objRisposta;
                }

                if (Seller.AttivitàList.Count <= 1)
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", "Non puoi eliminare il punto vendita .");
                    return objRisposta;
                }

                // Mostra un alert per chiedere conferma
                bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Sei sicuro di voler procedere con l'eliminazione? L'operazione non è recuperabile.", "Sì", "No");

                if (!confirmDelete)
                {
                    return objRisposta;
                }

                objRisposta = await dataPool.DeleteAttività(deletableAttività);

                if (objRisposta.Esito)
                {
                    Seller = dataPool.Seller;

                    objRisposta = await dataPool.LoadAttività();
                    if (!objRisposta.Esito)
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                else
                {
                    await pucPopupService.ShowAlertAsync("Attenzione", objRisposta.Errore.Messaggio);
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
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - DeleteAttività: {ex.Message}");
                }
            }

            return objRisposta;
        }

        #endregion

        #region AddAttività

        #region Place Autocomplete AddPage

        partial void OnAddressSearchAPTextChanged(string value)
        {
            Task.Run(async () =>
            {
                if (!CanSearchAPAddress) return;

                if (value.Length > 0) XMarkAPVisible = true;
                else XMarkAPVisible = false;

                await Task.Delay(300);
                if (AddressSearchAPText == value)
                {
                    await SearchAPAddressesAsync();
                }
            });
        }

        [RelayCommand]
        public void ResetChiaveAP_()
        {
            AddressSearchAPText = string.Empty;
        }

        [RelayCommand]
        private void HideSuggestionsAP()
        {
            IsAddressSuggestionsAPVisible = false;
            AddressSuggestionsAP.Clear();
        }

        [RelayCommand]
        private async Task SearchAPAddressesAsync()
        {

            if (string.IsNullOrWhiteSpace(AddressSearchAPText) || AddressSearchAPText.Length < 3)
            {
                AddressSuggestionsAP.Clear();
                IsAddressSuggestionsAPVisible = false;
                return;
            }

            try
            {
                var suggestions = await placesService.GetPlacePredictionsAsync("Ascoli Piceno," + AddressSearchAPText);
                AddressSuggestionsAP = suggestions;
                IsAddressSuggestionsAPVisible = suggestions.Any();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore ricerca indirizzi:", ex.Message);

            }
        }

        [RelayCommand]
        private async Task SelectAddressAPAsync(PlacePrediction selectedPrediction)
        {
            if (selectedPrediction == null) return;

            try
            {
                CanSearchAPAddress = false;
                // Ottieni dettagli completi dell'indirizzo
                var placeDetails = await placesService.GetPlaceDetailsAsync(selectedPrediction.PlaceId);

                if (placeDetails != null)
                {
                    PlaceDetails details = placeDetails;

                    Seller.NewAttività.Indirizzo = $"{GetAPComponent(placeDetails.AddressComponents, "route")} {GetAPComponent(placeDetails.AddressComponents, "street_number")}";
                    Seller.NewAttività.Città = GetAPComponent(placeDetails.AddressComponents, "locality") ??
                                                    GetAPComponent(placeDetails.AddressComponents, "administrative_area_level_3") ??
                                                    GetAPComponent(placeDetails.AddressComponents, "administrative_area_level_2");

                    Seller.NewAttività.Cap = GetAPComponent(placeDetails.AddressComponents, "postal_code");

                    Seller.NewAttività.Latitudine = details.Geometry.Location.Lat;
                    Seller.NewAttività.Longitudine = details.Geometry.Location.Lng;

                    // Aggiorna il testo di ricerca
                    AddressSearchAPText = placeDetails.FormattedAddress;

                    IsIndirizzoSelected = true;
                }
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore selezione indirizzo:", ex.Message);
            }
            finally
            {
                IsAddressSuggestionsAPVisible = false;
                AddressSuggestionsAP.Clear();
                CanSearchAPAddress = true;
            }
        }

        private string GetAPComponent(List<AddressComponent> components, string type)
        {
            return components
                .FirstOrDefault(c => c.Types.Contains(type))
                ?.LongName;
        }

        #endregion

        public void Reset_NewAttività()
        {
            dataPool.Seller.NewAttività.NomeInsegna = string.Empty;
            dataPool.Seller.NewAttività.Indirizzo = string.Empty;
            dataPool.Seller.NewAttività.Città = string.Empty;
            dataPool.Seller.NewAttività.Cap = string.Empty;
            dataPool.Seller.NewAttività.Descrizione = string.Empty;
            dataPool.Seller.NewAttività.SelectedCategoria = null;
            dataPool.Seller.NewAttività.Telefono = string.Empty;
            dataPool.Seller.NewAttività.Email = string.Empty;
            dataPool.Seller.NewAttività.SitoWeb = string.Empty;
            dataPool.Seller.NewAttività.WhatsApp = string.Empty;
            dataPool.Seller.NewAttività.Facebook = string.Empty;
            dataPool.Seller.NewAttività.Instagram = string.Empty;
            dataPool.Seller.NewAttività.Logo = null;
            dataPool.Seller.NewAttività.FotoList = null;

            Seller.NewAttività = dataPool.Seller.NewAttività;

            CategoriaSelezionata = "Scegli una categoria";
            AddressSearchAPText = string.Empty;

            IsIndirizzoSelected = false;
        }

        public void UpdateCategoriaSelezionata(bool IsAdd)
        {
            if (IsAdd)
            {
                if (Seller.NewAttività.SelectedCategoria != null)
                {
                    CategoriaSelezionata = Seller.NewAttività.SelectedCategoria.NomeCategoria;
                }
            }
            else
            {
                if (Seller.SelectedAttività.SelectedCategoria != null)
                {
                    CategoriaSelezionata = Seller.SelectedAttività.SelectedCategoria.NomeCategoria;
                }
            }
        }

        [RelayCommand]
        public async Task<Risposta> UploadFoto_AddPage_(string? isLogoParam)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                var status = await Permissions.RequestAsync<Permissions.Photos>();
                if (status != PermissionStatus.Granted)
                {
                    bool openSettings = await pucPopupService.ShowConfirmationAsync("Permessi", "È necessario concedere i permessi per inserire delle foto. Vuoi aprire le Impostazioni e modificarlo?");
                    if (openSettings) AppInfo.ShowSettingsUI();

                    objRisposta.Esito = false;
                    return objRisposta;
                }

                bool isLogo = !string.IsNullOrEmpty(isLogoParam);

                // Gestione separata per logo e foto
                if (isLogo)
                {
                    if (Seller.NewAttività.Logo != null)
                    {
                        // Mostra un messaggio di avviso
                        bool replaceLogo = await pucPopupService.ShowConfirmationAsync("Sostituire Logo", "Se selezioni un nuovo logo, il vecchio logo verrà sostituito. Vuoi continuare?");
                        if (!replaceLogo)
                        {
                            objRisposta.Esito = false;
                            return objRisposta;
                        }
                    }

                    var photo = await MediaPicker.Default.PickPhotoAsync();
                    if (photo != null)
                    {
                        string base64String = await Base64Converter.ConvertToBase64(photo);

                        // Crea un nuovo oggetto MediaM per il logo
                        var media = new MediaM
                        {
                            ImageFile = ImageSource.FromFile(photo.FullPath),

                            Base64String = base64String,
                            FileName = Path.GetFileName(photo.FullPath),
                            IsLogo = true
                        };

                        Seller.NewAttività.Logo = media;
                        objRisposta.Esito = true;
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                    }
                }
                else
                {
                    int fotoRimaste = 5;
                    if (Seller.NewAttività.FotoList != null)
                    {
                        fotoRimaste -= Seller.NewAttività.FotoList.Count;
                        if (fotoRimaste <= 0)
                        {
                            await pucPopupService.ShowAlertAsync("Limite raggiunto", "Puoi caricare massimo 5 foto.");
                            objRisposta.Esito = false;
                            return objRisposta;
                        }
                    }

                    //// Mostra un popup per scegliere la fonte della foto
                    //string action = await Application.Current.Windows[0].Page.DisplayActionSheet(
                    //    "Seleziona metodo", "Annulla", null, "Fotocamera", "Galleria");

                    //if (action == "Fotocamera")
                    //{

                    //    if (!MediaPicker.Default.IsCaptureSupported)
                    //    {
                    //        await pucPopupService.ShowAlertAsync("Errore", "La fotocamera non è supportata su questo dispositivo.");
                    //        objRisposta.Esito = false;
                    //        return objRisposta;
                    //    }

                    //    // Richiedi i permessi necessari per la fotocamera
                    //    var status = await Permissions.RequestAsync<Permissions.Camera>();
                    //    if (status != PermissionStatus.Granted)
                    //    {
                    //        await pucPopupService.ShowAlertAsync("Permessi", "È necessario concedere i permessi della fotocamera per scattare foto.");
                    //        objRisposta.Esito = false;
                    //        return objRisposta;
                    //    }

                    //    var boh = Seller.NewAttività.FotoList;

                    //    // Scatta una foto con la fotocamera
                    //    var photo = await MediaPicker.Default.CapturePhotoAsync();

                    //    if (photo == null)
                    //    {
                    //        objRisposta.Esito = false;
                    //        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto scattata");
                    //        return objRisposta;
                    //    }

                    //    var boh1 = Seller.NewAttività.FotoList;

                    //    var cacheDir = FileSystem.CacheDirectory;
                    //    var tempPath = Path.Combine(cacheDir, $"{DateTime.Now:yyyyMMdd_HHmmss}_orig.jpg");
                    //    using (var src = await photo.OpenReadAsync())
                    //    using (var dst = File.OpenWrite(tempPath))
                    //    {
                    //        await src.CopyToAsync(dst);
                    //        await dst.FlushAsync();
                    //    }


                    //    var boh2 = Seller.NewAttività.FotoList;

                    //    var initialResult = new FileResult(tempPath)
                    //    {
                    //        FileName = Path.GetFileName(tempPath)
                    //    };

                    //    var boh3 = Seller.NewAttività.FotoList;
                    //    await AggiungiNuovaFoto(initialResult);

                    //    objRisposta.Esito = true;
                    //}
                    //else if (action == "Galleria")
                    //{
                    //    var request = new MediaPickRequest(fotoRimaste, MediaFileType.Image)
                    //    {
                    //        Title = "Seleziona foto"
                    //    };

                    //    var pickResult = await MediaGallery.PickAsync(request);
                    //    var files = pickResult?.Files?.ToArray();

                    //    if (files is null || files.Length == 0)
                    //    {
                    //        objRisposta.Esito = false;
                    //        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                    //        return objRisposta;
                    //    }

                    //    int fotoAggiunte = 0;
                    //    foreach (var file in files)
                    //    {
                    //        var tempPath = Path.Combine(FileSystem.CacheDirectory,
                    //                                    $"{DateTime.Now:yyyyMMdd_HHmmss}{file.Extension}");

                    //        using (var src = await file.OpenReadAsync())
                    //        using (var dst = File.OpenWrite(tempPath))
                    //        {
                    //            await src.CopyToAsync(dst);
                    //            await dst.FlushAsync();
                    //        }

                    //        await AggiungiNuovaFoto(new FileResult(tempPath) { FileName = Path.GetFileName(tempPath) });
                    //        fotoAggiunte++;
                    //        file.Dispose();
                    //    }

                    //    objRisposta.Esito = true;

                    //    // Avvisa se l’utente aveva selezionato più file di quelli aggiunti
                    //    if (files.Length > fotoRimaste)
                    //    {
                    //        await pucPopupService.ShowAlertAsync("Attenzione",
                    //            $"Sono state caricate {fotoAggiunte} foto su {files.Length} selezionate. " +
                    //            "È stato raggiunto il limite massimo di 5 foto.");
                    //    }

                    //}
                    //else
                    //{
                    //    // L'utente ha annullato la selezione
                    //    objRisposta.Esito = false;
                    //}

                    //per ora solo galleria
                    var request = new MediaPickRequest(fotoRimaste, MediaFileType.Image)
                    {
                        Title = "Seleziona foto"
                    };

                    var pickResult = await MediaGallery.PickAsync(request);
                    var files = pickResult?.Files?.ToArray();

                    if (files is null || files.Length == 0)
                    {
                        objRisposta.Esito = false;
                        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                        return objRisposta;
                    }

                    int fotoAggiunte = 0;
                    foreach (var file in files)
                    {
                        var tempPath = Path.Combine(FileSystem.CacheDirectory,
                                                    $"{DateTime.Now:yyyyMMdd_HHmmss}.{file.Extension}");

                        using (var src = await file.OpenReadAsync())
                        using (var dst = File.OpenWrite(tempPath))
                        {
                            await src.CopyToAsync(dst);
                            await dst.FlushAsync();
                        }

                        await AggiungiNuovaFoto(new FileResult(tempPath) { FileName = Path.GetFileName(tempPath) });
                        fotoAggiunte++;
                        file.Dispose();
                    }

                    objRisposta.Esito = true;

                    // Avvisa se l’utente aveva selezionato più file di quelli aggiunti
                    if (files.Length > fotoRimaste)
                    {
                        await pucPopupService.ShowAlertAsync("Attenzione",
                            $"Sono state caricate {fotoAggiunte} foto su {files.Length} selezionate. " +
                            "È stato raggiunto il limite massimo di 5 foto.");
                    }

                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - UploadFotoAddPage: {ex.Message}");
            }

            return objRisposta;

            async Task AggiungiNuovaFoto(FileResult photo)
            {

                var boh4 = Seller.NewAttività.FotoList;
                string path = photo.FullPath;

                FileInfo infoMedia = new FileInfo(path);
                if (infoMedia.Length > 5 * 1024 * 1024)
                {
                    // Ridimensiona e comprimi
                    string optimizedPath = await ImageOptimizer.OptimizeAsync(
                        path,
                        maxDimension: 1200,
                        quality: 80
                    );

                    path = optimizedPath;
                    photo = new FileResult(optimizedPath)
                    {
                        FileName = Path.GetFileName(optimizedPath)
                    };
                }

                string base64String = await Base64Converter.ConvertToBase64(photo);

                // Crea un nuovo oggetto MediaM
                var media = new MediaM
                {
                    ImageFile = ImageSource.FromFile(path),

                    Base64String = base64String,
                    FileName = Path.GetFileName(path),
                    IsLogo = false
                };

                // Inizializza la lista se necessario
                if (Seller.NewAttività.FotoList == null)
                    Seller.NewAttività.FotoList = new ObservableCollection<MediaM>();

                // Aggiungi la foto alla collezione
                Seller.NewAttività.FotoList.Add(media);
            }
        }

        [RelayCommand]
        public async Task<Risposta> DeleteFoto_AddPage_(MediaM foto)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                // Mostra un alert per chiedere conferma
                bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Vuoi eliminare l'immagine?", "Sì", "No");

                if (!confirmDelete)
                {
                    return objRisposta;
                }

                if (Seller.NewAttività.FotoList != null && Seller.NewAttività.FotoList.Contains(foto))
                {
                    Seller.NewAttività.FotoList.Remove(foto);
                    objRisposta.Esito = true;
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Errore", "Foto non trovata nella lista");
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - DeleteFotoAddPage: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> AddAttività_()
        {
            Risposta objRisposta = new Risposta();

            try
            {
                IsLoading = true;

                var numeroTelPattern = @"^(?:\+?39|0039)?\s*(?:0\d{2,4}|3\d{2})(?:[\s.\-]?\d){5,8}$";

                var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (string.IsNullOrWhiteSpace(Seller.NewAttività.NomeInsegna))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il nome dell'Attività");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.NewAttività.Città))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Città non specificata. Si prega di scegliere un indirizzo comprensivo di tutti i dati richiesti.");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.NewAttività.Cap))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "CAP non specificato. Si prega di scegliere un indirizzo comprensivo di tutti i dati richiesti.");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.NewAttività.Indirizzo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Indirizzo non specificato. Si prega di scegliere un indirizzo comprensivo di tutti i dati richiesti.");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.NewAttività.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per l'Attività");
                    return objRisposta;
                }

                if (Seller.NewAttività.SelectedCategoria == null)
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Scegli una categoria per l'Attività");
                    return objRisposta;
                }
                else if (string.IsNullOrWhiteSpace(Seller.NewAttività.SelectedCategoria.NomeCategoria))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Scegli una categoria per l'Attività");
                    return objRisposta;
                }

                const string UrlPattern = @"^(?:https?://)?[\w-]+(\.[\w-]+)+(/[^\s]*)?$";

                if (!string.IsNullOrWhiteSpace(Seller.NewAttività.Facebook))
                {
                    var fb = Seller.NewAttività.Facebook.Trim();

                    if (!Regex.IsMatch(fb, UrlPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "URL Facebook non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrWhiteSpace(Seller.NewAttività.Instagram))
                {
                    var ig = Seller.NewAttività.Instagram.Trim();

                    if (!Regex.IsMatch(ig, UrlPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "URL Instagram non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrWhiteSpace(Seller.NewAttività.SitoWeb))
                {
                    var sito = Seller.NewAttività.SitoWeb.Trim();

                    if (!Regex.IsMatch(sito, UrlPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "URL del sito web non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrEmpty(Seller.NewAttività.Telefono))
                {
                    var telefono = Seller.NewAttività.Telefono.Trim();

                    if (!Regex.IsMatch(telefono, numeroTelPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Numero di telefono non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrEmpty(Seller.NewAttività.WhatsApp))
                {
                    var whatsapp = Seller.NewAttività.WhatsApp.Trim();

                    if (!Regex.IsMatch(whatsapp, numeroTelPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Numero WhatsApp non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrEmpty(Seller.NewAttività.Email))
                {
                    var email = Seller.NewAttività.Email.Trim();

                    if (!Regex.IsMatch(email, emailPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "E-mail non valida.");
                        return objRisposta;
                    }
                }

                dataPool.Seller.NewAttività = Seller.NewAttività;

                objRisposta = await dataPool.AddAttività();

                if (objRisposta.Esito)
                {

                    objRisposta = await dataPool.LoadAttività();
                    if (!objRisposta.Esito)
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }

                await GoBack_();
                await pucPopupService.ShowAlertAsync("Successo", "Punto Vendita aggiunto con successo");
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
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - AddAttività: {ex.Message}");
                }
            }
            finally { IsLoading = false; }

            return objRisposta;
        }

        #endregion

        #region ModifyAttività

        #region Place Autocomplete AddPage

        partial void OnAddressSearchMPTextChanged(string value)
        {
            // Trigger della ricerca con debounce
            Task.Run(async () =>
            {
                if (!CanSearchMPAddress) return;

                if (value.Length > 0) XMarkMPVisible = true;
                else XMarkMPVisible = false;

                await Task.Delay(300); // Attendi 300ms prima di cercare
                if (AddressSearchMPText == value) // Controlla se il testo è ancora lo stesso
                {
                    await SearchMPAddressesAsync();
                }
            });
        }

        [RelayCommand]
        public void ResetChiaveMP_()
        {
            AddressSearchMPText = string.Empty;
        }

        [RelayCommand]
        private void HideSuggestionsMP()
        {
            IsAddressSuggestionsMPVisible = false;
            AddressSuggestionsMP.Clear();
        }

        [RelayCommand]
        private async Task SearchMPAddressesAsync()
        {

            if (string.IsNullOrWhiteSpace(AddressSearchMPText) || AddressSearchMPText.Length < 3)
            {
                AddressSuggestionsMP.Clear();
                IsAddressSuggestionsMPVisible = false;
                return;
            }

            try
            {
                var suggestions = await placesService.GetPlacePredictionsAsync("Ascoli Piceno," + AddressSearchMPText);
                AddressSuggestionsMP = suggestions;
                IsAddressSuggestionsMPVisible = suggestions.Any();
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore ricerca indirizzi:", ex.Message);

            }
        }

        [RelayCommand]
        private async Task SelectAddressMPAsync(PlacePrediction selectedPrediction)
        {
            if (selectedPrediction == null) return;

            try
            {
                CanSearchMPAddress = false;
                // Ottieni dettagli completi dell'indirizzo
                var placeDetails = await placesService.GetPlaceDetailsAsync(selectedPrediction.PlaceId);

                if (placeDetails != null)
                {
                    PlaceDetails details = placeDetails;

                    Seller.SelectedAttività.Indirizzo = $"{GetComponent(placeDetails.AddressComponents, "route")} {GetComponent(placeDetails.AddressComponents, "street_number")}";
                    Seller.SelectedAttività.Città = GetComponent(placeDetails.AddressComponents, "locality") ??
                                                    GetComponent(placeDetails.AddressComponents, "administrative_area_level_3") ??
                                                    GetComponent(placeDetails.AddressComponents, "administrative_area_level_2");

                    Seller.SelectedAttività.Cap = GetComponent(placeDetails.AddressComponents, "postal_code");

                    Seller.SelectedAttività.Latitudine = details.Geometry.Location.Lat;
                    Seller.SelectedAttività.Longitudine = details.Geometry.Location.Lng;

                    // Aggiorna il testo di ricerca
                    AddressSearchMPText = placeDetails.FormattedAddress;

                    IsIndirizzoSelected = true;
                }
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Errore selezione indirizzo:", ex.Message);
            }
            finally
            {
                IsAddressSuggestionsMPVisible = false;
                AddressSuggestionsMP.Clear();
                CanSearchMPAddress = true;
            }
        }

        private string GetComponent(List<AddressComponent> components, string type)
        {
            return components
                .FirstOrDefault(c => c.Types.Contains(type))
                ?.LongName;
        }

        #endregion

        public async Task InitAttivitàPage()
        {
            try
            {
                if (!IsSpinnerActive && CanGetDetails) { await Get_Detail_Attività(); }

                CanGetDetails = true;

                await Load_Categories();

                if (!string.IsNullOrWhiteSpace(Seller.SelectedAttività.Indirizzo)) IsIndirizzoSelected = true;
                else IsIndirizzoSelected = false;
            }
            catch (Exception ex)
            {
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - InitAttivitàPage: {ex.Message}");
            }
        }

        public async Task<Risposta> Get_Detail_Attività()
        {
            Risposta objRisposta = new Risposta();
            try
            {
                IsSpinnerActive = true;
                await navigation.NavigateToModalPage(new SellerSpinnerPage());

                objRisposta = await dataPool.GetDetailAttività();

                if (objRisposta.Esito)
                {
                    Seller.SelectedAttività = dataPool.Seller.SelectedAttività;

                    CategoriaSelezionata = string.Empty;
                    if (Seller.SelectedAttività.SelectedCategoria != null) { CategoriaSelezionata = Seller.SelectedAttività.SelectedCategoria.NomeCategoria; }
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                await navigation.GoBackFromModal();

                if (objRisposta.Errore.Numero == "401")
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Utente non autorizzato");
                    await navigation.NavigateToPage<LoginPage>();
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - GetDetailAttività: {ex.Message}");
                }
            }

            await navigation.GoBackFromModal();
            IsSpinnerActive = false;

            return objRisposta;
        }

        [RelayCommand]
        public void ShowCategorie_()
        {
            IsCategorieVisible = !IsCategorieVisible;

            if (IsCategorieVisible)
            {
                CategorieButtonTxt = "Annulla Modifica";
            }
            else
            {
                CategorieButtonTxt = "Modifica Categoria";
                Seller.SelectedAttività.SelectedCategoria = null;
            }
        }

        [RelayCommand]
        public async Task<Risposta> UploadFoto_ModifyPage_(string? isLogoParam)
        {
            Risposta objRisposta = new Risposta();
            CanGetDetails = false;

            try
            {
                var status = await Permissions.RequestAsync<Permissions.Photos>();
                if (status != PermissionStatus.Granted)
                {
                    bool openSettings = await pucPopupService.ShowConfirmationAsync("Permessi", "È necessario concedere i permessi per inserire delle foto. Vuoi aprire le Impostazioni e modificarlo?");
                    if (openSettings) AppInfo.ShowSettingsUI();

                    objRisposta.Esito = false;
                    return objRisposta;
                }

                bool isLogo = !string.IsNullOrEmpty(isLogoParam);

                // Gestione separata per logo e foto
                if (isLogo)
                {
                    if (Seller.SelectedAttività.Logo != null)
                    {
                        // Mostra un messaggio di avviso
                        bool replaceLogo = await pucPopupService.ShowConfirmationAsync("Sostituire Logo", "Se selezioni un nuovo logo, il vecchio logo verrà sostituito. Vuoi continuare?");
                        if (!replaceLogo)
                        {
                            objRisposta.Esito = false;
                            return objRisposta;
                        }
                    }

                    var photo = await MediaPicker.Default.PickPhotoAsync();
                    if (photo != null)
                    {
                        string base64String = await Base64Converter.ConvertToBase64(photo);

                        // Crea un nuovo oggetto MediaM per il logo
                        var media = new MediaM
                        {
                            ImageFile = ImageSource.FromFile(photo.FullPath),

                            Base64String = base64String,
                            FileName = Path.GetFileName(photo.FullPath),
                            IsLogo = true
                        };

                        Seller.SelectedAttività.Logo = media;
                        objRisposta.Esito = true;
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                    }
                }
                else
                {
                    int fotoRimaste = 5;
                    if (Seller.SelectedAttività.FotoList != null)
                    {
                        fotoRimaste -= Seller.SelectedAttività.FotoList.Count;
                        if (fotoRimaste <= 0)
                        {
                            await pucPopupService.ShowAlertAsync("Limite raggiunto", "Puoi caricare massimo 5 foto.");
                            objRisposta.Esito = false;
                            return objRisposta;
                        }
                    }

                    //// Mostra un popup per scegliere la fonte della foto
                    //string action = await Application.Current.Windows[0].Page.DisplayActionSheet(
                    //    "Seleziona metodo", "Annulla", null, "Fotocamera", "Galleria");

                    //if (action == "Fotocamera")
                    //{
                    //    if (!MediaPicker.Default.IsCaptureSupported)
                    //    {
                    //        await pucPopupService.ShowAlertAsync("Errore", "La fotocamera non è supportata su questo dispositivo.");
                    //        objRisposta.Esito = false;
                    //        return objRisposta;
                    //    }

                    //    // Richiedi i permessi necessari per la fotocamera
                    //    var status = await Permissions.RequestAsync<Permissions.Camera>();
                    //    if (status != PermissionStatus.Granted)
                    //    {
                    //        await pucPopupService.ShowAlertAsync("Permessi", "È necessario concedere i permessi della fotocamera per scattare foto.");
                    //        objRisposta.Esito = false;
                    //        return objRisposta;
                    //    }

                    //    // Scatta una foto con la fotocamera
                    //    var photo = await MediaPicker.Default.CapturePhotoAsync();
                    //    if (photo == null)
                    //    {
                    //        objRisposta.Esito = false;
                    //        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto scattata");
                    //        return objRisposta;
                    //    }

                    //    var cacheDir = FileSystem.CacheDirectory;
                    //    var tempPath = Path.Combine(cacheDir, $"{DateTime.Now:yyyyMMdd_HHmmss}_orig.jpg");
                    //    using (var src = await photo.OpenReadAsync())
                    //    using (var dst = File.OpenWrite(tempPath))
                    //    {
                    //        await src.CopyToAsync(dst);
                    //        await dst.FlushAsync();
                    //    }

                    //    var initialResult = new FileResult(tempPath)
                    //    {
                    //        FileName = Path.GetFileName(tempPath)
                    //    };

                    //    await AggiungiNuovaFoto(initialResult);

                    //    objRisposta.Esito = true;
                    //}
                    //else if (action == "Galleria")
                    //{
                    //    var request = new MediaPickRequest(fotoRimaste, MediaFileType.Image)
                    //    {
                    //        Title = "Seleziona foto"
                    //    };

                    //    var pickResult = await MediaGallery.PickAsync(request);
                    //    var files = pickResult?.Files?.ToArray();

                    //    if (files is null || files.Length == 0)
                    //    {
                    //        objRisposta.Esito = false;
                    //        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                    //        return objRisposta;
                    //    }

                    //    int fotoAggiunte = 0;
                    //    foreach (var file in files)
                    //    {
                    //        var tempPath = Path.Combine(FileSystem.CacheDirectory,
                    //                                    $"{DateTime.Now:yyyyMMdd_HHmmss}{file.Extension}");

                    //        using (var src = await file.OpenReadAsync())
                    //        using (var dst = File.OpenWrite(tempPath))
                    //        {
                    //            await src.CopyToAsync(dst);
                    //            await dst.FlushAsync();
                    //        }

                    //        await AggiungiNuovaFoto(new FileResult(tempPath) { FileName = Path.GetFileName(tempPath) });
                    //        fotoAggiunte++;
                    //        file.Dispose();
                    //    }

                    //    objRisposta.Esito = true;

                    //    // Avvisa se l’utente aveva selezionato più file di quelli aggiunti
                    //    if (files.Length > fotoRimaste)
                    //    {
                    //        await pucPopupService.ShowAlertAsync("Attenzione",
                    //            $"Sono state caricate {fotoAggiunte} foto su {files.Length} selezionate. " +
                    //            "È stato raggiunto il limite massimo di 5 foto.");
                    //    }
                    //}
                    //else
                    //{
                    //    // L'utente ha annullato la selezione
                    //    objRisposta.Esito = false;
                    //}

                    //per ora solo galleria
                    var request = new MediaPickRequest(fotoRimaste, MediaFileType.Image)
                    {
                        Title = "Seleziona foto"
                    };

                    var pickResult = await MediaGallery.PickAsync(request);
                    var files = pickResult?.Files?.ToArray();

                    if (files is null || files.Length == 0)
                    {
                        objRisposta.Esito = false;
                        await pucPopupService.ShowAlertAsync("Errore", "Nessuna foto selezionata");
                        return objRisposta;
                    }

                    int fotoAggiunte = 0;
                    foreach (var file in files)
                    {
                        var tempPath = Path.Combine(FileSystem.CacheDirectory,
                                                    $"{DateTime.Now:yyyyMMdd_HHmmss}.{file.Extension}");

                        using (var src = await file.OpenReadAsync())
                        using (var dst = File.OpenWrite(tempPath))
                        {
                            await src.CopyToAsync(dst);
                            await dst.FlushAsync();
                        }

                        await AggiungiNuovaFoto(new FileResult(tempPath) { FileName = Path.GetFileName(tempPath) });
                        fotoAggiunte++;
                        file.Dispose();
                    }

                    objRisposta.Esito = true;

                    // Avvisa se l’utente aveva selezionato più file di quelli aggiunti
                    if (files.Length > fotoRimaste)
                    {
                        await pucPopupService.ShowAlertAsync("Attenzione",
                            $"Sono state caricate {fotoAggiunte} foto su {files.Length} selezionate. " +
                            "È stato raggiunto il limite massimo di 5 foto.");
                    }
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - UploadFotoModifyPage: {ex.Message}");
            }

            return objRisposta;

            async Task AggiungiNuovaFoto(FileResult photo)
            {
                string path = photo.FullPath;

                FileInfo infoMedia = new FileInfo(path);
                if (infoMedia.Length > 5 * 1024 * 1024)
                {
                    // Ridimensiona e comprimi
                    string optimizedPath = await ImageOptimizer.OptimizeAsync(
                        path,
                        maxDimension: 1200,
                        quality: 80
                    );

                    path = optimizedPath;
                    photo = new FileResult(optimizedPath)
                    {
                        FileName = Path.GetFileName(optimizedPath)
                    };
                }


                string base64String = await Base64Converter.ConvertToBase64(photo);

                // Crea un nuovo oggetto MediaM
                var media = new MediaM
                {
                    ImageFile = ImageSource.FromFile(path),
                    Base64String = base64String,
                    FileName = Path.GetFileName(path),
                    IsLogo = false
                };

                // Inizializza la lista se necessario
                if (Seller.SelectedAttività.FotoList == null)
                    Seller.SelectedAttività.FotoList = new ObservableCollection<MediaM>();

                // Aggiungi la foto alla collezione
                Seller.SelectedAttività.FotoList.Add(media);
            }
        }

        [RelayCommand]
        public async Task<Risposta> DeleteFoto_ModifyPage_(MediaM foto)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                // Mostra un alert per chiedere conferma
                bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Vuoi eliminare l'immagine?", "Sì", "No");

                if (!confirmDelete)
                {
                    return objRisposta;
                }

                if (Seller.SelectedAttività.FotoList != null && Seller.SelectedAttività.FotoList.Contains(foto))
                {
                    Seller.SelectedAttività.FotoList.Remove(foto);
                    objRisposta.Esito = true;
                }
                else
                {
                    objRisposta.Esito = false;
                    await pucPopupService.ShowAlertAsync("Errore", "Foto non trovata nella lista");
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - DeleteFotoModifyPage: {ex.Message}");
            }

            return objRisposta;
        }

        [RelayCommand]
        public async Task<Risposta> ConfermaModificheAttività_()
        {
            Risposta objRisposta = new Risposta();
            try
            {

                IsLoading = true;

                var numeroTelPattern = @"^(?:\+?39|0039)?\s*(?:0\d{2,4}|3\d{2})(?:[\s.\-]?\d){5,8}$";

                var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.NomeInsegna))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci il nome dell'Attività");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.Città))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Città non specificata. Si prega di scegliere un indirizzo comprensivo di tutti i dati richiesti.");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.Cap))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "CAP non specificato. Si prega di scegliere un indirizzo comprensivo di tutti i dati richiesti.");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.Indirizzo))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Indirizzo non specificato. Si prega di scegliere un indirizzo comprensivo di tutti i dati richiesti.");
                    return objRisposta;
                }

                if (string.IsNullOrWhiteSpace(Seller.SelectedAttività.Descrizione))
                {
                    await pucPopupService.ShowAlertAsync("Errore", "Inserisci una descrizione per l'Attività");
                    return objRisposta;
                }

                const string UrlPattern = @"^(?:https?://)?[\w-]+(\.[\w-]+)+(/[^\s]*)?$";

                if (!string.IsNullOrWhiteSpace(Seller.SelectedAttività.Facebook))
                {
                    var fb = Seller.SelectedAttività.Facebook.Trim();

                    if (!Regex.IsMatch(fb, UrlPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "URL Facebook non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrWhiteSpace(Seller.SelectedAttività.Instagram))
                {
                    var ig = Seller.SelectedAttività.Instagram.Trim();

                    if (!Regex.IsMatch(ig, UrlPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "URL Instagram non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrWhiteSpace(Seller.SelectedAttività.SitoWeb))
                {
                    var sito = Seller.SelectedAttività.SitoWeb.Trim();

                    if (!Regex.IsMatch(sito, UrlPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "URL del sito web non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrEmpty(Seller.SelectedAttività.Telefono))
                {
                    var telefono = Seller.SelectedAttività.Telefono.Trim();

                    if (!Regex.IsMatch(telefono, numeroTelPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Numero di telefono non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrEmpty(Seller.SelectedAttività.WhatsApp))
                {
                    var whatsapp = Seller.SelectedAttività.WhatsApp.Trim();

                    if (!Regex.IsMatch(whatsapp, numeroTelPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "Numero WhatsApp non valido.");
                        return objRisposta;
                    }
                }

                if (!string.IsNullOrEmpty(Seller.SelectedAttività.Email))
                {
                    var email = Seller.SelectedAttività.Email.Trim();

                    if (!Regex.IsMatch(email, emailPattern))
                    {
                        await pucPopupService.ShowAlertAsync("Errore", "E-mail non valida.");
                        return objRisposta;
                    }
                }

                dataPool.Seller.SelectedAttività = Seller.SelectedAttività;

                objRisposta = await dataPool.ModifyAttività();

                if (objRisposta.Esito)
                {
                    objRisposta = await dataPool.LoadAttività();
                    if (!objRisposta.Esito)
                    {
                        throw new Exception(objRisposta.Errore.Messaggio);
                    }
                    dataPool.Seller.MainMenuPage = "SellerHome";
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
                await GoBack_();
                await pucPopupService.ShowAlertAsync("Successo", "Punto Vendita modificato con successo");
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
                    await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerAttivitàVM - ConfermaModificheAttività: {ex.Message}");
                }
            }
            finally { IsLoading = false; }

            return objRisposta;
        }

        [RelayCommand]
        public async Task VisualizzaPreview_()
        {
            bool confirmDelete = await pucPopupService.ShowConfirmationAsync("Conferma", "Le modifiche non salvate saranno eliminate. Continuare?", "Sì", "No");

            if (!confirmDelete)
            {
                return ;
            }

            await navigation.NavigateToPage<SellerAddAttivitàPage>();
        }

        public async Task<Risposta> InitAttivitàPreview()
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

                Seller.SelectedAttività.OfferteWSListHeight = 110;
                Seller.SelectedAttività.OfferteWoSListHeight = 100;

                if (Seller.SelectedAttività is null)
                {
                    SetIconVisibility(false, false, false, false, false);
                    ChangeSocialVisibility_("");
                    return objRisposta;
                }

                IsWebSiteIconVisible = !string.IsNullOrEmpty(Seller.SelectedAttività.SitoWeb);
                IsPhoneIconVisible = !string.IsNullOrEmpty(Seller.SelectedAttività.Telefono);
                IsWhatsappIconVisible = !string.IsNullOrEmpty(Seller.SelectedAttività.WhatsApp);
                IsInstagramIconVisible = !string.IsNullOrEmpty(Seller.SelectedAttività.Instagram);
                IsFacebookIconVisible = !string.IsNullOrEmpty(Seller.SelectedAttività.Facebook);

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
                    await pucPopupService.ShowAlertAsync("Eccezione", $"SeAVM - InitAttivitàPreview: {ex.Message}");
                }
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
                    objRisposta = await dataPool.GetDetailPreview();

                    if (objRisposta.Esito)
                    {
                        Seller.SelectedAttività = dataPool.Seller.SelectedAttività;

                        if (Seller.SelectedAttività.OfferteWoSList != null)
                        {
                            Seller.SelectedAttività.OfferteWoSList = new ObservableCollection<OffertaM>(
                                Seller.SelectedAttività.OfferteWoSList.OrderBy(o => o.DataFine)
                            );
                        }

                        IsOfferteWSListVisible = Seller.SelectedAttività.OfferteWSList?.Any() ?? false;
                        IsOfferteWoSListVisible = Seller.SelectedAttività.OfferteWoSList?.Any() ?? false;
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
                    objRisposta = await dataPool.GetFotoPreview();

                    if (objRisposta.Esito)
                    {
                        Seller.SelectedAttività.Logo = dataPool.Seller.SelectedAttività.Logo;
                        Seller.SelectedAttività.FotoList = dataPool.Seller.SelectedAttività.FotoList;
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
            mapOpener.OpenAsync(Seller.SelectedAttività.Latitudine, Seller.SelectedAttività.Longitudine, Seller.SelectedAttività.NomeInsegna);
        }

        [RelayCommand]
        public void OffertaWSTapped_(OffertaM selectedOfferta)
        {
            if (selectedOfferta.IsOffertaWSExtended)
            {
                selectedOfferta.IsOffertaWSExtended = false;
                selectedOfferta.OffertaWSHeight = 110;

                bool anyExtended = Seller.SelectedAttività.OfferteWSList
                                   .Any(x => x.IsOffertaWSExtended);

                if (!anyExtended) Seller.SelectedAttività.OfferteWSListHeight = 110;
            }
            else
            {
                Seller.SelectedAttività.OfferteWSListHeight = 200;

                selectedOfferta.IsOffertaWSExtended = true;
                selectedOfferta.OffertaWSHeight = 200;
            }
        }

        [RelayCommand]
        public void OffertaWoSTapped_(OffertaM selectedOfferta)
        {
            if (selectedOfferta.IsOffertaWoSExtended)
            {
                selectedOfferta.IsOffertaWoSExtended = false;
                selectedOfferta.OffertaWoSHeight = 100;

                bool anyExtended = Seller.SelectedAttività.OfferteWoSList
                                   .Any(x => x.IsOffertaWoSExtended);

                if (!anyExtended) Seller.SelectedAttività.OfferteWoSListHeight = 100;
            }
            else
            {
                Seller.SelectedAttività.OfferteWoSListHeight = 200;

                selectedOfferta.IsOffertaWoSExtended = true;
                selectedOfferta.OffertaWoSHeight = 200;
            }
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
                "WebSite" => Seller.SelectedAttività?.SitoWeb,
                "Instagram" => Seller.SelectedAttività?.Instagram,
                "Facebook" => Seller.SelectedAttività?.Facebook,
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
                await pucPopupService.ShowAlertAsync("Chiamata non disponibile", "Questo dispositivo non supporta l’apertura del dialer.");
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

    }
}

