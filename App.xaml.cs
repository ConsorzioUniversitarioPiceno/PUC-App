using PUC.CustomResult;
using PUC.MVVM.AppShells;
using PUC.MVVM.Views;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentAccess;
using PUC.MVVM.Views.Student.StudentMainMenu;
using PUC.MVVM.Views.Seller.SellerAccess;
using PUC.MVVM.Views.Ente.EnteAccess;
using PUC.MVVM.Views.Ente.EnteMainMenu;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Services;
using PUC.MVVM.ViewModels.SharedViewModels;
using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC
{
    public partial class App : Application
    {
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            var splashScreen = serviceProvider.GetRequiredService<SplashScreen>();
            MainPage = splashScreen;
        }
    }
}