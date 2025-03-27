using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using PUC.MVVM.Models;
using PUC.MVVM.Services;
using PUC.MVVM.Views.Ente.EnteMainMenu;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentMainMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.SharedViewModels
{
    public partial class SplashScreenVM : ObservableObject
    {

        private readonly IDataPool dataPool;
        private readonly INavigationService navigation;
        private readonly IPucPopupService pucPopupService;

        [ObservableProperty]
        private UtenteM _utente;

        public SplashScreenVM(IDataPool cDataPool, INavigationService cNavigation, IPucPopupService cPucPopupService)
        {
            dataPool = cDataPool;
            navigation = cNavigation;
            pucPopupService = cPucPopupService;

            Utente = new UtenteM();
        }
        public async Task InitApp()
        {
            Utente.Username = await SecureStorage.GetAsync("username");
            Utente.Password = await SecureStorage.GetAsync("password");
            Utente.TipoAccount = await SecureStorage.GetAsync("TipoAccount");

            await Task.Delay(1500).ContinueWith(t =>
            {
                MainThread.InvokeOnMainThreadAsync(async () =>
                {

                    if (string.IsNullOrEmpty(Utente.Username) || string.IsNullOrEmpty(Utente.Password) || string.IsNullOrEmpty(Utente.TipoAccount))
                    {
                        await navigation.NavigateToPage<LoginPage>();
                    }
                    else
                    {
                        dataPool.Login(Utente);

                        switch (Utente.TipoAccount)
                        {
                            case "Esercente":
                                await navigation.NavigateToPage<SellerHomePage>();
                                break;

                            case "Ente":
                                await navigation.NavigateToPage<EnteHomePage>();
                                break;

                            case "Studente":
                                await navigation.NavigateToPage<StudentHomePage>();
                                break;
                        }
                    }

                });
            });

        }
    }
}
