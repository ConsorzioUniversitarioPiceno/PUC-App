using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerOffertePage : ContentView
{
    public SellerOffertePage()
    {
        InitializeComponent();

    }

    private async void OnRemainingItemsThresholdReached(object sender, EventArgs e)
    {
        if (BindingContext is SellerMainMenuVM viewModel)
        {
            await viewModel.LoadOfferte_();
        }
    }

    private void Entry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (xMark != null)
        {
            bool visible = e.NewTextValue?.Length > 0;
            xMark.IsVisible = visible;
        }
    }
}