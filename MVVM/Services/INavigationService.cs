using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Services
{
    public interface INavigationService
    {
        Task NavigateToPage<T>() where T : Page;
        void GoToPage(Page destinationPage);
        Task NavigateToPage(Page destinationPage);
        Task NavigateToPage(Page destinationPage, object viewModel);
        Task NavigateToModalPage(Page destinationPage, object viewModel);
        Task GoBack();
        Task GoBackTwice();
        Task GoBackFromModal();
    }
}
