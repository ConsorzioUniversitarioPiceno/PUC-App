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

                        HomeIconColor = "#E65C00";
                        CurrentPage = navigation.GetPageAsync<StudentHomePage>();

                        break;

                    case "StudentEventi":

                        EventiIconColor = "#E65C00";
                        CurrentPage = navigation.GetPageAsync<StudentEventiPage>();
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
    }
}
