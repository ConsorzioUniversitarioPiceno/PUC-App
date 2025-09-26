using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using PUC.CustomResult;
using PUC.MVVM.Views;
using PUC.MVVM.Views.SharedView;
using The49.Maui.BottomSheet;

namespace PUC.MVVM.Services
{
    public class NavigationService : INavigationService
    {

        private readonly IServiceProvider serviceProvider;
        private readonly IPucPopupService pucPopupService;

        private Popup activePopup;

        private BottomSheet activeBottomSheet;
        public bool IsBottomSheetOpen => activeBottomSheet?.Window is not null;

        public NavigationService(IServiceProvider cServiceProvider, IPucPopupService cPucPopupService)
        {
            serviceProvider = cServiceProvider;
            pucPopupService = cPucPopupService;
        }

        //public Task<ContentView> GetPageAsync<T>() where T : ContentView
        //{
        //    ContentView page = serviceProvider.GetRequiredService<T>();
        //    return Task.FromResult(page);
        //}

        public ContentView GetPageAsync<T>() where T : ContentView
        {
            ContentView page = serviceProvider.GetRequiredService<T>();
            return page;
        }

        public async Task NavigateToPage<T>() where T : Page
        {
            var destinationPage = serviceProvider.GetRequiredService<T>();
            var loadingView = new LoadingPage();

            // Push the loading page onto the navigation stack
            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                await navigationPage.PushAsync(loadingView);
            }
            else
            {
                Application.Current.MainPage = new NavigationPage(loadingView);
            }

            // Navigate to the destination page
            if (Application.Current.MainPage is NavigationPage navPage)
            {
                await navPage.PushAsync(destinationPage);
            }
            else
            {
                Application.Current.MainPage = new NavigationPage(destinationPage);
            }

            // Remove the loading page from the navigation stack
            if (Application.Current.MainPage.Navigation.NavigationStack.Contains(loadingView))
            {
                Application.Current.MainPage.Navigation.RemovePage(loadingView);
            }
        }

        public async Task ShowPopupAsync<T>() where T : Popup
        {
            activePopup = serviceProvider.GetRequiredService<T>();
            await Application.Current.MainPage.ShowPopupAsync(activePopup);
        }

        public async Task ClosePopupAsync()
        {
            if (activePopup != null)
            {
                await activePopup.CloseAsync();
                activePopup = null;
            }
        }

        //public async Task ShowBottomSheetAsync<T>() where T : BottomSheet
        //{
        //    activeBottomSheet = serviceProvider.GetRequiredService<T>();
        //    await activeBottomSheet.ShowAsync(Application.Current.MainPage.Window);
        //}

        //public async Task CloseBottomSheetAsync()
        //{
        //    if (activeBottomSheet != null)
        //    {
        //        await activeBottomSheet.DismissAsync();
        //        activeBottomSheet = null;
        //    }
        //}

        public async Task ShowBottomSheetAsync<T>(object? bindingContext = null) where T : BottomSheet
        {
            // risolvi dal DI; T dovrebbe essere registrato come Transient
            var sheet = serviceProvider.GetRequiredService<T>();

            if (bindingContext is not null)
                sheet.BindingContext = bindingContext;

            // quando lo sheet si chiude (anche via swipe), azzera il riferimento
            sheet.Dismissed += (_, __) =>
            {
                if (activeBottomSheet == sheet) activeBottomSheet = null;
            };

            activeBottomSheet = sheet;

            // prendi una Window valida (evita NullReference in edge-case all’avvio)
            var window = Application.Current?.Windows?.FirstOrDefault()
                         ?? Application.Current?.MainPage?.Window
                         ?? throw new InvalidOperationException("Nessuna Window disponibile.");

            await sheet.ShowAsync(window);
        }

        public async Task CloseBottomSheetAsync()
        {
            if (activeBottomSheet?.Window is not null)
                await activeBottomSheet.DismissAsync();

            activeBottomSheet = null;
        }

        // Chiude se aperto, ritorna true se ha consumato il back
        public bool TryDismissCurrentBottomSheet()
        {
            if (activeBottomSheet?.Window is not null)
            {
                _ = activeBottomSheet.DismissAsync(); 
                return true;
            }
            return false;
        }

        public void GoToPage(Page destinationPage)
        {
            Application.Current.MainPage = destinationPage;
        }

        public async Task NavigateToPage(Page destinationPage)
        {
            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                await navigationPage.PushAsync(destinationPage);
            }
            else
            {
                Application.Current.MainPage = new NavigationPage(destinationPage);
            }
        }

        public async Task NavigateToPage(Page destinationPage, object viewModel)
        {
            var loadingView = new LoadingPage();

            await Application.Current.MainPage.Navigation.PushAsync(loadingView);

            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                destinationPage.BindingContext = viewModel;
                await navigationPage.PushAsync(destinationPage);
            }
            else
            {
                destinationPage.BindingContext = viewModel;
                Application.Current.MainPage = new NavigationPage(destinationPage);
            }

            if (Application.Current.MainPage.Navigation.NavigationStack.Contains(loadingView))
            {
                Application.Current.MainPage.Navigation.RemovePage(loadingView);
            }
        }

        public async Task NavigateToModalPage(Page destinationPage)
        {
            await Application.Current.MainPage.Navigation.PushModalAsync(destinationPage);
        }

        public async Task GoBack()
        {
            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                await navigationPage.Navigation.PopAsync();
            }
            else
            {
                await pucPopupService.ShowAlertAsync("Attenzione", "Non è possibile tornare indietro da questo punto, se necessario riavviare l'app");
            }
        }

        public async Task GoBackFromModal()
        {
            if (Application.Current.MainPage.Navigation.ModalStack.Count > 0)
            {
                await Application.Current.MainPage.Navigation.PopModalAsync();
            }
        }
    }
}
