using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace PUC.MVVM.Models
{
    public partial class EventoM : ObservableObject
    {

        [ObservableProperty]
        private string? _titolo;

        [ObservableProperty]
        private string? _descrizione;

        [ObservableProperty]
        private DateTime _data;

        [ObservableProperty]
        private TimeSpan _orario;

        [ObservableProperty]
        private string? _location;

        [ObservableProperty]
        private ObservableCollection<string>? _pathFoto;

        [ObservableProperty]
        private bool? _hasLimitedSeats;

        [ObservableProperty]
        private int _totalSeats;

        [ObservableProperty]
        private int _bookedSeats;

        [ObservableProperty]
        private int _availableSeats;

        [ObservableProperty]
        private TipoEvento _tipo;

        [ObservableProperty]
        private bool? _isFree;

        [ObservableProperty]
        private decimal? _prezzo;

        [ObservableProperty]
        private TipoScontoEvento _tipoSconto;

        [ObservableProperty]
        private decimal? _percentualeSconto;

        [ObservableProperty]
        private decimal? _scontoEuro;

        //public bool InviaNotifica { get; set; }

    }

    public enum TipoEvento
    {
        Nessuno,
        Gratuito,
        APagamento
    }

    public enum TipoScontoEvento
    {
        Nessuno,
        ScontoPercentuale,
        ScontoEuro
    }

}
