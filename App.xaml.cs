using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;

namespace PUC
{
    public partial class App : Application
    {
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            var mainPage = serviceProvider.GetRequiredService<SplashScreen>();
            //var mainPage = serviceProvider.GetRequiredService<SplashScreen>();
            MainPage = mainPage;
            
        }
    }
}