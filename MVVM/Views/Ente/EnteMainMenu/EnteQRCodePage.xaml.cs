using PUC.MVVM.ViewModels.EnteViewModels;
using ZXing.Net.Maui;

namespace PUC.MVVM.Views.Ente.EnteMainMenu;

public partial class EnteQRCodePage : ContentView
{
	public EnteQRCodePage(EnteMainMenuVM viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        if (BindingContext is EnteMainMenuVM viewModel && e?.Results?.Any() == true)
        {
            // Considera solo il primo codice trovato
            var firstResult = e.Results.FirstOrDefault();
            if (firstResult != null)
            {
                await viewModel.VerificaQrCodeStudente(firstResult.Value);

            }
        }
    }
}