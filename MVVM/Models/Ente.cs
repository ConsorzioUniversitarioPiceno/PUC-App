namespace PUC.MVVM.Models
{
    public class Ente
    {
        public Guid IdEnte { get; set; }
        public string? CodiceFiscale { get; set; }
        public string? NomeEnte { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Indirizzo { get; set; }
        public string? Provincia { get; set; }
        public string? Città { get; set; }
        public string? Descrizione { get; set; }
        public string? StatoCandidatura { get; set; }
        public string? SitoWeb { get; set; }
        public string? WhatsApp { get; set; }
        public string? Facebook { get; set; }
        public string? Instagram { get; set; }
        public string? TikTok { get; set; }
        public string? PathLogo { get; set; }
        public List<string>? PathFoto { get; set; }
        public List<Evento>? EventiList { get; set; }
        public List<Notifica>? NotificheList { get; set; }
        public List<Statistica>? StatisticheList { get; set; }
        public int? Rating { get; set; }

    }

}
