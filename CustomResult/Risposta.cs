using System.Runtime.CompilerServices;

namespace PUC.CustomResult
{
    public class Risposta
    {
        private readonly string applicazione = "Piceno_University_Card";

        /// <summary>
        /// Costruttore predefinito. Imposta Esito a false.
        /// </summary>
        public Risposta()
        {
            Errore = new Errore();
            Esito = false;
        }

        /// <summary>
        /// Nome dell'applicazione che ha generato la risposta.
        /// </summary>
        public string Applicazione => applicazione;

        /// <summary>
        /// Testo aggiuntivo per descrivere il risultato.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Indica se l'operazione è stata completata senza errori.
        /// </summary>
        public bool Esito { get; set; }

        /// <summary>
        /// Il risultato dell'operazione, se disponibile.
        /// </summary>
        public object Risultato { get; set; }

        /// <summary>
        /// Dettagli sugli errori verificatisi durante l'operazione.
        /// </summary>
        public Errore Errore { get; set; }
    }
}
