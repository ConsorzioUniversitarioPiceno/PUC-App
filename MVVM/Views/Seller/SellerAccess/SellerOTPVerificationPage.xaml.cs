namespace PUC.MVVM.Views.Seller.SellerAccess;

public partial class SellerOTPVerificationPage : ContentPage
{
    public SellerOTPVerificationPage()
    {
        InitializeComponent();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        HiddenEntry.Focus();
    }
}