using CommunityToolkit.Maui.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Services
{
    public interface INavigationService
    {
        Task<ContentView> GetPageAsync<T>() where T : ContentView;
        Task NavigateToPage<T>() where T : Page;
        Task ShowPopupAsync<T>() where T : Popup;
        Task ClosePopupAsync();
        void GoToPage(Page destinationPage);
        Task NavigateToPage(Page destinationPage);
        Task NavigateToPage(Page destinationPage, object viewModel);
        Task NavigateToModalPage(Page destinationPage, object viewModel);
        Task GoBack();
        Task GoBackFromModal();
    }
}
