using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public class Studente
    {

        public Guid IdStudente { get; set; }
        public string? Nome { get; set; }
        public string? Cognome { get; set; }
        public string? Università { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int? Eta { get; set; }
        public string? Indirizzo { get; set; }
        public string? Telefono { get; set; }
        public string? CorsoDiLaurea { get; set; }
        public string? PathQRCode { get; set; }
        public List<string>? CategorieDiInteresse { get; set; }
        public List<Notifica>? NotificheList { get; set; }
        public List<Attività>? LikedAttività { get; set; }
        public List<Evento>? BookedEvents { get; set; }

    }

}
