using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Student.StudentMainMenu;

namespace PUC
{
    public partial class App : Application
    {
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            //var mainPage = serviceProvider.GetRequiredService<StudentAttivitàDetailPage>();
            var mainPage = serviceProvider.GetRequiredService<SplashScreen>();
            MainPage = new NavigationPage(mainPage);
            
        }
    }
}