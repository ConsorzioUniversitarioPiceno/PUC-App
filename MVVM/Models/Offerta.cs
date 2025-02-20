namespace PUC.MVVM.Models
{
    public class Offerta
    {
        public string? Titolo { get; set; }
        public string? Descrizione { get; set; }
        public bool? HasExpiration { get; set; }
        public DateTime DataInizio { get; set; }
        public DateTime DataFine { get; set; }
        public bool? IsExpired { get; set; }
        public TipoOfferta Tipo { get; set; }
        public decimal? PercentualeSconto { get; set; }
        public decimal? ScontoEuro { get; set; }

        //public bool InviaNotifica { get; set; }

    }

    public enum TipoOfferta
    {
        Nessuno,
        Omaggio,
        ScontoPercentuale,
        ScontoEuro
    }

}
