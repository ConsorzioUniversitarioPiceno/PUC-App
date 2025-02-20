namespace PUC.MVVM.Models
{
    public class Evento
    {
        public string? Titolo { get; set; }
        public string? Descrizione { get; set; }
        public DateTime Data { get; set; }
        public TimeSpan Orario { get; set; }
        public string? Location { get; set; }
        public List<string>? PathFoto { get; set; }
        public bool? HasLimitedSeats { get; set; }
        public int TotalSeats { get; set; }
        public int BookedSeats { get; set; }
        public int AvailableSeats { get; set; }
        public TipoEvento Tipo { get; set; }
        public bool? IsFree { get; set; }
        public decimal? Prezzo { get; set; }
        public TipoScontoEvento TipoSconto { get; set; }
        public decimal? PercentualeSconto { get; set; }
        public decimal? ScontoEuro { get; set; }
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
