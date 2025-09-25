using CommunityToolkit.Maui.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The49.Maui.BottomSheet;

namespace PUC.MVVM.Services
{
    public interface INavigationService
    {
        ContentView GetPageAsync<T>() where T : ContentView;
        Task NavigateToPage<T>() where T : Page;
        Task ShowPopupAsync<T>() where T : Popup;
        Task ClosePopupAsync();
        Task ShowBottomSheetAsync<T>(object? bindingContext = null) where T : BottomSheet;
        Task CloseBottomSheetAsync();
        bool TryDismissCurrentBottomSheet();
        void GoToPage(Page destinationPage);
        Task NavigateToPage(Page destinationPage);
        Task NavigateToPage(Page destinationPage, object viewModel);
        Task NavigateToModalPage(Page destinationPage);
        Task GoBack();
        Task GoBackFromModal();
    }
}
