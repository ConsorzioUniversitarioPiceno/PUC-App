using PUC.MVVM.ViewModels.SellerViewModels;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerStatistichePage : ContentView
{
	public SellerStatistichePage()
	{
		InitializeComponent();

        if (BindingContext is SellerMainMenuVM vm)
        {
            vm.StatsLoaded += () =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TxnGauge.StartAnimation();
                });
            };
        }
    }
}