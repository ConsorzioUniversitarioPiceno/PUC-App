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
                        objRisposta.Errore = new Errore("HandleResponse", "1.0", "Response body is empty");
                    }
                    break;

                case System.Net.HttpStatusCode.BadRequest:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "400", "Bad request");
                    break;

                case System.Net.HttpStatusCode.Unauthorized:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "401", "Unauthorized");
                    break;

                case System.Net.HttpStatusCode.Forbidden:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "403", "Forbidden");
                    break;

                case System.Net.HttpStatusCode.NotFound:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "404", "Not found");
                    break;

                case System.Net.HttpStatusCode.MethodNotAllowed:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "405", "Method Not Allowed");
                    break;

                case System.Net.HttpStatusCode.NotAcceptable:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "406", "Not Acceptable");
                    break;

                case System.Net.HttpStatusCode.RequestTimeout:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "408", "Request Timeout");
                    break;


                default:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "1.5", "Unexpected status code");
                    break;
            }

            return objRisposta;
        }
    }
}
