using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace PUC.MVVM.Models
{
    public partial class AttivitàM : ObservableObject
    {

        [ObservableProperty]
        private Guid _idInsegna;

        [ObservableProperty]
        private string? _nomeInsegna;

        [ObservableProperty]
        private string? _indirizzo;

        [ObservableProperty]
        private string? _provincia;

        [ObservableProperty]
        private string? _città;

        [ObservableProperty]
        private string? _telefono;

        [ObservableProperty]
        private string? _email;

        [ObservableProperty]
        private string? _descrizione;

        [ObservableProperty]
        private string? _sitoWeb;

        [ObservableProperty]
        private string? _whatsApp;

        [ObservableProperty]
        private string? _facebook;

        [ObservableProperty]
        private string? _instagram;

        [ObservableProperty]
        private string? _tikTok;

        [ObservableProperty]
        private int? _rating;

        [ObservableProperty]
        private CategorieM _selectedCategoria;

        [ObservableProperty]
        private ObservableCollection<CategorieM>? _categorie;

        [ObservableProperty]
        private MediaM? _sellerLogo;

        [ObservableProperty]
        private ObservableCollection<MediaM>? _sellerFoto;

        [ObservableProperty]
        private ObservableCollection<OffertaM>? _offerteList;

        [ObservableProperty]
        private ObservableCollection<NotificaM>? _notificheList;

        [ObservableProperty]
        private ObservableCollection<StatisticaM>? _statisticheList;

    }

}
