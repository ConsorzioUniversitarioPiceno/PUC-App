using PUC.MVVM.ViewModels.SellerViewModels;
using ZXing.Net.Maui;

namespace PUC.MVVM.Views.Seller.SellerMainMenu;

public partial class SellerQRCodePage : ContentView
{
	public SellerQRCodePage(SellerMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        if (BindingContext is SellerMainMenuVM viewModel && e?.Results?.Any() == true)
        {
            // Considera solo il primo codice trovato
            var firstResult = e.Results.FirstOrDefault();
            if (firstResult != null)
            {
                cameraBarcodeReaderView.IsDetecting = false;

                await viewModel.VerificaQrCodeStudente(firstResult.Value);

                cameraBarcodeReaderView.IsDetecting = true;
            }
        }
    }

}