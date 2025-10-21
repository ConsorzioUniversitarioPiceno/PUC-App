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
        const string PermStatus = "0";
        public static async Task<string> GenerateToken()
        {

#if ANDROID

    if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            var status = await Permissions.CheckStatusAsync<Permissions.PostNotifications>();

            if (status != PermissionStatus.Granted)
            {
                bool askedBefore = (await SecureStorage.GetAsync(PermStatus)) == "Denied";

                if (!askedBefore)
                {
                    status = await Permissions.RequestAsync<Permissions.PostNotifications>();
                    await SecureStorage.SetAsync(PermStatus, "Denied");  
                }
            }
        }

#endif
             
#if ANDROID || IOS

            Risposta objRisposta = new Risposta();

            try
            {
                await CrossFirebaseCloudMessaging.Current.CheckIfValidAsync();
                objRisposta.Text = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();
                objRisposta.Esito = true;


                return objRisposta.Text;
            }
            catch (Exception ex)
            {
                objRisposta.Esito = false;
                objRisposta.Text = string.Empty;
                objRisposta.Errore = new Errore("GenerateToken", "1.0", ex.Message);

                return objRisposta.Text;
            }
#endif
        }
    }
}
