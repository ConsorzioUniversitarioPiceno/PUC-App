using PUC.CustomResult;
using PUC.MVVM.Views;
using PUC.MVVM.Views.SharedView;

namespace PUC.MVVM.Services
{
    public class NavigationService : INavigationService
    {

        private readonly IServiceProvider serviceProvider;
        private readonly IPucPopupService pucPopupService;

        public NavigationService(IServiceProvider cServiceProvider, IPucPopupService cPucPopupService)
        {
            serviceProvider = cServiceProvider;
            pucPopupService = cPucPopupService;
        }

        public Task<ContentView> GetPageAsync<T>() where T : ContentView
        {
            ContentView page = serviceProvider.GetRequiredService<T>();
            return Task.FromResult(page);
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


        public void GoToPage(Page destinationPage)
        {
            Application.Current.MainPage = destinationPage;
        }

        public async Task NavigateToPage(Page destinationPage)
        {
            var loadingView = new LoadingPage();

            await Application.Current.MainPage.Navigation.PushAsync(loadingView);

            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                await navigationPage.PushAsync(destinationPage);
            }
            else
            {
                Application.Current.MainPage = new NavigationPage(destinationPage);
            }

            if (Application.Current.MainPage.Navigation.NavigationStack.Contains(loadingView))
            {
                Application.Current.MainPage.Navigation.RemovePage(loadingView);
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

        public async Task NavigateToModalPage(Page destinationPage, object viewModel)
        {
            var loadingView = new LoadingPage();

            await Application.Current.MainPage.Navigation.PushAsync(loadingView);

            destinationPage.BindingContext = viewModel;
            await Application.Current.MainPage.Navigation.PushModalAsync(destinationPage);

            if (Application.Current.MainPage.Navigation.NavigationStack.Contains(loadingView))
            {
                Application.Current.MainPage.Navigation.RemovePage(loadingView);
            }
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

        public async Task GoBackTwice()
        {
            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                var navigationStack = navigationPage.Navigation.NavigationStack;
                if (navigationStack.Count > 1)
                {
                    await navigationPage.Navigation.PopAsync();
                    if (navigationStack.Count > 2)
                    {
                        await navigationPage.Navigation.PopAsync();
                    }
                }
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
            else
            {
                await pucPopupService.ShowAlertAsync("Attenzione", $"Non è possibile tornare indietro da questo punto, se necessario riavviare l'app");
            }
        }
    }
}
