using PUC.CustomResult;

namespace PUC.MVVM.Utilities
{
    public static class HttpResponseHandler
    {
        public static async Task<Risposta> HandleResponseAsync(HttpResponseMessage response)
        {
            Risposta objRisposta = new Risposta();

            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.OK:
                    string responseBody = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(responseBody))
                    {
                        objRisposta.Esito = true;
                        objRisposta.Text = responseBody;
                    }
                    else
                    {
                        objRisposta.Esito = false;
                        objRisposta.Errore = new Errore("HandleResponse", "1.0", "Non è stato possibile caricare i dati");
                    }
                    break;

                case System.Net.HttpStatusCode.Continue:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "100", "Continua");
                    break;

                case System.Net.HttpStatusCode.BadRequest:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "400", "Richiesta non valida");
                    break;
                
                case System.Net.HttpStatusCode.Unauthorized:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "401", "Richiesta non autorizzata. Credenziali errate.");
                    break;

                case System.Net.HttpStatusCode.Forbidden:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "403", "Accesso negato.");
                    break;

                case System.Net.HttpStatusCode.NotFound:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "404", "La risorsa che stai cercando non è stata trovata.");
                    break;

                case System.Net.HttpStatusCode.MethodNotAllowed:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "405", "Metodo non consentito");
                    break;

                case System.Net.HttpStatusCode.NotAcceptable:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "406", "La richiesta non può essere completata con i dati forniti.");
                    break;

                case System.Net.HttpStatusCode.RequestTimeout:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "408", "La richiesta ha impiegato troppo tempo.");
                    break;

                case System.Net.HttpStatusCode.Conflict:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "409", "Non è possibile completare la registrazione. Email già registrata.");
                    break;

                default:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "500", "Codice di stato inatteso");
                    break;
            }

            return objRisposta;
        }
    }
}
