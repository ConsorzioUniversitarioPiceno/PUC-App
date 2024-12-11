using CommunityToolkit.Maui.Views;
using PUC.MVVM.ViewModels.SharedViewModels;
using PUC.MVVM.Views;
using PUC.MVVM.Views.SharedView;

namespace PUC.CustomResult
{
    public static class ShowPopup
    {
        public static void ShowErrorPopup(string popupMessage)
        {
            var viewModel = new PopupViewModel
            {
                PopupMessage = popupMessage
            };

            var popup = new PopupView();
            popup.BindingContext = viewModel;
            Application.Current.MainPage.ShowPopup(popup);
        }

        public static async Task ShowPopupView(Popup popupPage, object popupViewModel)
        {
            popupPage.BindingContext = popupViewModel;
            Application.Current.MainPage.ShowPopup(popupPage);
        }
  

        public static async Task ClosePopup()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}
