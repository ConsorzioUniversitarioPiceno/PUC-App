using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.SellerViewModels
{
    public partial class SellerHomePageVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private SellerM _seller;

        [ObservableProperty]
        private AttivitàM _attività;

        public SellerHomePageVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Seller = dataPool.Seller;
            Attività = dataPool.Attività;
        }

        [RelayCommand] public async Task GoTo_Profile_() { await navigation.NavigateToPage<SellerProfilePage>(); }
        [RelayCommand] public async Task GoTo_ListaAttività_() { await navigation.NavigateToPage<SellerListaAttivitàPage>(); }
        //[RelayCommand] public async Task GoTo_Notifiche_() { await navigation.NavigateToPage<>(); }
        [RelayCommand] public async Task GoTo_GestioneOfferte_() { await navigation.GetPageAsync<SellerOffertePage>(); }
        [RelayCommand] public async Task GoTo_GestioneNotifiche_() { await navigation.GetPageAsync<SellerNotifichePage>(); }
        [RelayCommand] public async Task GoTo_GestioneInsegna_() { await navigation.NavigateToPage<SellerAttivitàPage>(); }
        [RelayCommand] public async Task GoTo_VisualizzaStatistiche_() { await navigation.GetPageAsync<SellerStatistichePage>(); }

    }
}
