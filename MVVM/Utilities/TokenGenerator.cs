using Plugin.Firebase.CloudMessaging;
using PUC.CustomResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Utilities
{
    public static class TokenGenerator
    {
        public static async Task<string> GenerateToken()
        {
#if ANDROID || IOS

            Risposta objRisposta = new Risposta();

            try
            {
                await CrossFirebaseCloudMessaging.Current.CheckIfValidAsync();
                objRisposta.Text = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();
                objRisposta.Esito = true;

                Console.WriteLine($"Token: {objRisposta.Text}");

                return objRisposta.Text;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Errore = new Errore("GenerateToken", "1.0", ex.Message);

                return objRisposta.Text;
            }
#endif
        }
    }
}
