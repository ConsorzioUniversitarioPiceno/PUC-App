using PUC.MVVM.Views.Student.StudentMainMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Utilities
{
    public static class Constants
    {
        public static readonly string AppVersion = "1.2";
        public static readonly string KeyApiPlace = "AIzaSyCrULENBekp9r3DEjF1Os3KCF-4gYcpCoY";
        public static readonly string CupContatti = "https://www.cup.ap.it/contatti/";


#if DEBUG

        public static readonly string BaseUrl = "http://192.168.1.119:8086/ws-puk-3.4.4";

#elif STAGING

        public static readonly string BaseUrl = "https://ws-puc.dynapp.it/ws-puk-3.4.4";
#else

        public static readonly string BaseUrl = "https://picenouniversitycard.it/";
#endif

    }
}
