using CommunityToolkit.Mvvm.ComponentModel;

namespace PUC.MVVM.Models
{
    public partial class NotificaM : ObservableObject
    {
        [ObservableProperty]
        private int _idNotifica;

        [ObservableProperty]
        private string? _titolo;

        [ObservableProperty]
        private string? _descrizione;

        [ObservableProperty]
        private DateTime _dataInvio;

        [ObservableProperty]
        private TimeSpan _oraInvio;

    }

}
