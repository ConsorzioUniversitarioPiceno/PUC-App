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

namespace PUC
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new EnteAddEventoPage();

        }
    }
}