using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.SellerViewModels
{
    public partial class SellerMainMenuVM : ObservableObject
    {
        private readonly INavigationService navigation;

        [ObservableProperty]
        private ContentPage _currentPage;

        public SellerMainMenuVM(INavigationService cNavigation)
        {
            navigation = cNavigation;
            InitializeCurrentPageAsync();
        }

        private async Task InitializeCurrentPageAsync()
        {
            await navigation.NavigateToPage<SellerHomePage>();
        }

        [RelayCommand]
        private async Task Navigate(string pageName)
        {
            switch (pageName)
            {
                case "SellerHome":
                    await navigation.NavigateToPage<SellerHomePage>();
                    break;
                case "SellerOfferte":
                    await navigation.NavigateToPage<SellerOffertePage>();
                    break;
                case "SellerQRCode":
                    await navigation.NavigateToPage<SellerQRCodePage>();
                    break;
                case "SellerStatistiche":
                    await navigation.NavigateToPage<SellerNotifichePage>();
                    break;
                case "SellerProfile":
                    await navigation.NavigateToPage<SellerStatistichePage>();
                    break;
            }
        }
    }
}
