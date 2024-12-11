using PUC.MVVM.Views;
using PUC.MVVM.Views.SharedView;

namespace PUC.CustomResult
{
    public static class NavigationService
    {
        public static void GoToPage(Page destinationPage)
        {
            Application.Current.MainPage = destinationPage;
        }

        public static async Task NavigateToPage(Page destinationPage)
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
        public static async Task NavigateToPage(Page destinationPage, object viewModel)
        {
            // Mostra la LoadingView
            var loadingPage = new LoadingPage();
            
            await Application.Current.MainPage.Navigation.PushAsync(loadingPage);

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

            // Rimuovi la LoadingView
            Application.Current.MainPage.Navigation.RemovePage(loadingPage);
        }

        public static async Task NavigateToModalPage(Page destinationPage, object viewModel)
        {
            // Mostra la LoadingView
            var loadingPage = new LoadingPage();

            await Application.Current.MainPage.Navigation.PushAsync(loadingPage);

            // Imposta il ViewModel alla pagina di destinazione
            destinationPage.BindingContext = viewModel;

            // Esegui la navigazione modale
            await Application.Current.MainPage.Navigation.PushModalAsync(destinationPage);

            // Rimuovi la LoadingView
            Application.Current.MainPage.Navigation.RemovePage(loadingPage);
        }


        public static async Task GoBack()
        {
            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                await navigationPage.Navigation.PopAsync();
            }
            else 
            {
                ShowPopup.ShowErrorPopup("Non è possibile tornare indietro da questo punto, se necessario riavviare l'app");
            }
        }

        public static async Task GoBackTwice()
        {
            if (Application.Current.MainPage is NavigationPage navigationPage)
            {
                // Ottieni la stack di navigazione
                var navigationStack = navigationPage.Navigation.NavigationStack;

                // Controlla se ci sono almeno due pagine nella stack
                if (navigationStack.Count > 1) // Almeno 2 pagine (la pagina corrente + una pagina precedente)
                {
                    // Pop per la prima volta
                    await navigationPage.Navigation.PopAsync();

                    // Dopo il primo pop, controlla di nuovo la stack
                    if (navigationStack.Count > 2) // Controlla se ci sono almeno 3 pagine (quindi possiamo fare un secondo pop)
                    {
                        // Pop per la seconda volta
                        await navigationPage.Navigation.PopAsync();
                    }
                }
            }
            else
            {
                ShowPopup.ShowErrorPopup("Non è possibile tornare indietro da questo punto, se necessario riavviare l'app");
            }
        }

        public static async Task GoBackFromModal()
        {
            // Controlla se ci sono pagine modali nello stack
            if (Application.Current.MainPage.Navigation.ModalStack.Count > 0)
            {
                await Application.Current.MainPage.Navigation.PopModalAsync();
            }
            else
            {
                ShowPopup.ShowErrorPopup("Non è possibile tornare indietro da una pagina modale, se necessario riavviare l'app");
            }
        }

    }
}
