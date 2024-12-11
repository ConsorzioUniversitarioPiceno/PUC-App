namespace PUC.CustomResult
{
    public class Errore
    {
        // Campi privati e costanti
        private readonly string applicazione = "Piceno_University_Card";
        private bool saveOnDb = false;
        private int id;
        private string jsonInput;

        // Costruttori
        public Errore()
        {
            Giorno = DateTime.Now;
            ConcurrencyLock_ForceExit = false;
            Items = new List<string>();
        }

        public Errore(string origine, string numero, string messaggio)
            : this()
        {
            Origine = origine;
            Numero = numero;
            Messaggio = messaggio;
        }

        public int IDErroreDB
        {
            get
            {
                return id;
            }
        }

        public bool SaveOnDb
        {
            get
            {
                return saveOnDb;
            }
        }

        public string Numero
        {
            get;
            set;
        }

        public string Messaggio 
        {
            get; 
            set;
        }

        public string Applicazione
        {
            get
            {
                return applicazione;
            }
        }

        public DateTime Giorno
        { 
            get; 
            set;
        }

        public string Origine 
        {
            get; 
            set;
        }

        public bool ConcurrencyLock_ForceExit 
        {
            get;
            set;
        }

        public List<string> Items
        {
            get; 
            set;
        }

        public string PrintErrore()
        {
            return $"Errore {Numero}: {Messaggio} ({Origine})";
        }
    }
}
