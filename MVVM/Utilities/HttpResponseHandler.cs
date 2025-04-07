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
                        objRisposta.Errore = new Errore("HandleResponse", "1.0", "Response body is empty.");
                    }
                    break;

                case System.Net.HttpStatusCode.BadRequest:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "1.1", "Bad request.");
                    break;

                case System.Net.HttpStatusCode.Unauthorized:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "1.2", "Unauthorized.");
                    break;

                case System.Net.HttpStatusCode.NotFound:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "1.3", "Not found.");
                    break;

                default:
                    objRisposta.Esito = false;
                    objRisposta.Errore = new Errore("HandleResponse", "1.4", "Unexpected status code.");
                    break;
            }

            return objRisposta;
        }
    }
}
