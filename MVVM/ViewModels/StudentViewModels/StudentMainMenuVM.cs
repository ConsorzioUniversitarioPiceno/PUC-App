using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.CustomResult;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentMainMenu;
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

        #region IconColor

        [ObservableProperty]
        private string _homeIconColor;

        [ObservableProperty]
        private string _eventiIconColor;

        [ObservableProperty]
        private string _mapsIconColor;

        [ObservableProperty]
        private string _profileIconColor;

        #endregion

        #region AttivitàList

        [ObservableProperty]
        private string? _chiaveAttività = string.Empty;
        [ObservableProperty]
        private string? _chiaveAttivitàOld;
        [ObservableProperty]
        private int _currentAttivitàPage = 0;
        [ObservableProperty]
        private int _pageSize = 20;
        [ObservableProperty]
        private bool _isAttivitàLoading;
        [ObservableProperty]
        private bool _hasMoreItems = true;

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
                    pageName = dataPool.Seller.MainMenuPage;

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

                    case "SellerQRCode":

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
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - Navigate: {ex.Message}");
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
        public async Task<Risposta> LoadAttivitàStud_(CategorieM? categoria)
        {
            Risposta objRisposta = new Risposta();
            try
            {
                if (ChiaveAttivitàOld == null || ChiaveAttività.Trim() != ChiaveAttivitàOld.Trim())
                {
                    CurrentAttivitàPage = 0;
                    HasMoreItems = true;
                    ChiaveAttivitàOld = ChiaveAttività;
                    if (Studente.AttivitàList != null && Studente.AttivitàList.Any())
                    {
                        Studente.AttivitàList.Clear();
                    }
                    else
                    {
                        Studente.AttivitàList = new ObservableCollection<AttivitàM>();
                    }
                }

                if (IsAttivitàLoading || !HasMoreItems) return new Risposta();

                IsAttivitàLoading = true;

                if(categoria != null) dataPool.Studente.SelectedCategoria = categoria;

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
                }
                else
                {
                    throw new Exception(objRisposta.Errore.Messaggio);
                }
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                await pucPopupService.ShowAlertAsync("Eccezione", $"Errore SellerMainMenuVM - LoadAttivitàStud: {ex.Message}");
            }

            finally { IsAttivitàLoading = false; }

            return objRisposta;
        }

        #endregion 

        #region Eventi

        #endregion

        #region QrCode

        #endregion

        #region Maps

        #endregion

        #region Profile

        #endregion





    }
}
