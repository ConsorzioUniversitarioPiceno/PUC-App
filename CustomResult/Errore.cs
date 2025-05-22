using System.Net;

namespace PUC.CustomResult
{
    public class Errore
    {

        public Errore()
        {
        }
        public Errore(string origine, string numero, string messaggio)
        {
            Origine = origine;
            Numero = numero;
            Messaggio = messaggio;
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

        public string Origine 
        {
            get; 
            set;
        }
   
    }
}
