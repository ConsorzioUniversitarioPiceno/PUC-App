using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using PUC.MVVM.Services;
using PUC.MVVM.Utilities;
using PUC.MVVM.ViewModels.SharedViewModels;
using PUC.MVVM.ViewModels.SellerViewModels;
using PUC.MVVM.ViewModels.EnteViewModels;
using PUC.MVVM.ViewModels.StudentViewModels;
using PUC.MVVM.Views.SharedView;
using PUC.MVVM.Views.Seller.SellerAccess;
using PUC.MVVM.Views.Seller.SellerMainMenu;
using PUC.MVVM.Views.Ente.EnteAccess;
using PUC.MVVM.Views.Ente.EnteMainMenu;
using PUC.MVVM.Views.Student.StudentAccess;
using PUC.MVVM.Views.Student.StudentMainMenu;
using Plugin.Firebase.CloudMessaging;
using Microsoft.Maui.LifecycleEvents;
using ZXing.Net.Maui.Controls;
using Maui.GoogleMaps.Hosting;
using The49.Maui.BottomSheet;


#if IOS
using UIKit;
using Foundation;
using Plugin.Firebase.Core.Platforms.iOS;
#elif ANDROID
using Microsoft.Maui.Controls.Compatibility.Platform.Android;
using Plugin.Firebase.Core.Platforms.Android;
#endif

namespace PUC
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {

            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("Borderless", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToAndroid());
#elif IOS
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
                handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
            });

            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("Borderless", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToAndroid());
#elif IOS
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
                handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
            });

            Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("Borderless", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToAndroid());
#elif IOS
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
                handler.PlatformView.Layer.BorderColor = UIKit.UIColor.Clear.CGColor;
#endif
            });

            Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("Borderless", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToAndroid());
#elif IOS
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
                handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
            });

            Microsoft.Maui.Handlers.TimePickerHandler.Mapper.AppendToMapping("Borderless", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToAndroid());
#elif IOS
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
                handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
            });


            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseBarcodeReader()
                .UseMauiCommunityToolkit()
                .RegisterFirebaseServices()
                .UseBottomSheet()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                    fonts.AddFont("Poppins-SemiBold.ttf", "PoppinsSemibold");
                    fonts.AddFont("fa-brands-400.ttf", "FontAwesomeBrands");
                    fonts.AddFont("fa-regular-400.ttf", "FontAwesomeRegular");
                    fonts.AddFont("fa-solid-900.ttf", "FontAwesomeSolid");
                });

#if ANDROID
            builder.UseGoogleMaps();
#elif IOS
            builder.UseGoogleMaps(Constants.MapsSdkIOS);
#endif


#if DEBUG
            builder.Logging.AddDebug();
#endif


            #region DI

            // Registrazione del servizio
            builder.Services.AddSingleton<IDataPool, DataPool>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();
            builder.Services.AddSingleton<IPucPopupService, PucPopupService>();
            builder.Services.AddHttpClient<IPlacesService, PlacesService>();
            builder.Services.AddSingleton<IMapOpener, MapOpener>();

            //ViewModels

            //Shared
            builder.Services.AddTransient<SplashScreenVM>();
            builder.Services.AddTransient<LoginVM>();

            //Seller
            builder.Services.AddTransient<SellerSignUpVM>();
            builder.Services.AddTransient<SellerMainMenuVM>();
            builder.Services.AddTransient<SellerProfileVM>();
            builder.Services.AddTransient<SellerAttivitàVM>();

            //Ente
            builder.Services.AddTransient<EnteSignUpVM>();
            builder.Services.AddTransient<EnteMainMenuVM>();

            //Studente
            builder.Services.AddTransient<StudentSignUpVM>();
            builder.Services.AddTransient<StudentMainMenuVM>();

            //Views

            //Shared Views
            builder.Services.AddTransient<SplashScreen>();
            builder.Services.AddTransient<UserRoleSelectionPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RecuperoPasswordPopup>();

            //MainMenu Views 
            builder.Services.AddTransient<SellerMainMenuPage>();
            builder.Services.AddTransient<StudentMainMenuPage>();

            //Seller Views
            builder.Services.AddTransient<SellerRegistrationPage>();
            builder.Services.AddTransient<SellerTermsPage>();
            builder.Services.AddTransient<SellerInformativaPage>();
            builder.Services.AddTransient<SellerHomePage>();
            builder.Services.AddTransient<SellerProfilePage>();
            builder.Services.AddTransient<StudentInformativaProfilePage>();
            builder.Services.AddTransient<SellerListaAttivitàPage>();
            builder.Services.AddTransient<SellerAttivitàPage>();
            builder.Services.AddTransient<AttivitàPreview>();
            builder.Services.AddTransient<PreviewOffertaDetailPopup>();
            builder.Services.AddTransient<PreviewOffertaDetailBottomSheet>();
            builder.Services.AddTransient<SellerAddAttivitàPage>();
            builder.Services.AddTransient<SellerOffertePage>();
            builder.Services.AddTransient<SellerAddOffertaPage>();
            builder.Services.AddTransient<SellerOffertaDetailPage>();
            builder.Services.AddTransient<SellerNotifichePage>();
            builder.Services.AddTransient<SellerAddNotificaPage>();
            builder.Services.AddTransient<SellerNotificaDetailPage>();
            builder.Services.AddTransient<SellerQRCodePage>();
            builder.Services.AddTransient<SellerStatistichePage>();

            //Ente Views
            builder.Services.AddTransient<EnteRegistrationPage>();
            builder.Services.AddTransient<EnteTermsPage>();
            builder.Services.AddTransient<EnteInformativaPage>();
            builder.Services.AddTransient<CandidaturaInCorsoPage>();
            builder.Services.AddTransient<CandidaturaApprovata>();
            builder.Services.AddTransient<CandidaturaRifiutata>();
            builder.Services.AddTransient<EnteMainMenuPage>();
            builder.Services.AddTransient<EnteHomePage>();
            builder.Services.AddTransient<EnteEventiPage>();
            builder.Services.AddTransient<EnteAddEventoPage>();
            builder.Services.AddTransient<EnteEventoDetailPage>();
            builder.Services.AddTransient<EnteNotifichePage>();
            builder.Services.AddTransient<EnteAddNotificaPage>();
            builder.Services.AddTransient<EnteNotificaDetailPage>();
            builder.Services.AddTransient<EnteQRCodePage>();
            builder.Services.AddTransient<EnteStatistichePage>();
            builder.Services.AddTransient<EnteProfilePage>();

            //Studente Views
            builder.Services.AddTransient<StudentRegistrationPage>();
            builder.Services.AddTransient<StudentOtpPage>();
            builder.Services.AddTransient<StudentTermsPage>();
            builder.Services.AddTransient<StudentInformativaPage>();
            builder.Services.AddTransient<StudentHomePage>(); 
            builder.Services.AddTransient<StudentBachecaPage>();
            builder.Services.AddTransient<StudentFeedbackPage>();
            builder.Services.AddTransient<StudentAttivitàDetailPage>();
            builder.Services.AddTransient<StudentEventiPage>();
            builder.Services.AddTransient<StudentEventDetailPage>();
            builder.Services.AddTransient<StudentOffertaDetailPopup>();
            builder.Services.AddTransient<StudentOffertaDetailBottomSheet>();
            builder.Services.AddTransient<StudentMapsPage>();
            builder.Services.AddTransient<StudentInfoWindowBottomSheet>();
            builder.Services.AddTransient<StudentEventInfoWindowBottomSheet>();
            builder.Services.AddTransient<StudentQRCodePage>();
            builder.Services.AddTransient<StudentProfilePage>();

            #endregion

            var app = builder.Build();

            HookNotificationTappedOnce(app.Services);

            return app;
        }

        public static MauiAppBuilder RegisterFirebaseServices(this MauiAppBuilder builder)
        {
            builder.ConfigureLifecycleEvents(events =>
            {
#if IOS
                events.AddiOS(iOS => iOS.WillFinishLaunching((_, __) =>
                {
                    CrossFirebase.Initialize();
                    FirebaseCloudMessagingImplementation.Initialize();
                    return false;
                }));
#elif ANDROID
                events.AddAndroid(android => android.OnCreate((activity, _) =>
                    CrossFirebase.Initialize(activity)));
#endif
            });

            return builder;
        }

        private static bool _notificationTappedHooked;

        private static void HookNotificationTappedOnce(IServiceProvider services)
        {
            if (_notificationTappedHooked)
                return;

            _notificationTappedHooked = true;

            CrossFirebaseCloudMessaging.Current.NotificationTapped += async (sender, e) =>
            {
                try
                {
                    var data = e?.Notification?.Data;
                    if (data == null || data.Count == 0) return;

                    if (!data.TryGetValue("tipo", out var tipoValue))  return;

                    var tipo = tipoValue?.ToString()?.Trim().ToLowerInvariant();
                    if (string.IsNullOrEmpty(tipo))  return;

                    data.TryGetValue("id", out var id);

                    var navService = services.GetService<INavigationService>();
                    if (navService == null)
                        return;

                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        var start = DateTime.UtcNow;
                        while (Application.Current?.MainPage == null &&
                               (DateTime.UtcNow - start).TotalMilliseconds < 3000)
                        {
                            await Task.Delay(50);
                        }

                        var dataPool = services.GetService<IDataPool>();
                        var navigation = services.GetService<INavigationService>();

                        dataPool.Push.IsFromNotification = true;
                        dataPool.Push.Tipo = tipo;
                        dataPool.Push.Id = id;

                        if (dataPool.IsAppReady)
                        {
                            dataPool.Seller.MainMenuPage = "StudentHome";
                            await navigation.NavigateToPage<StudentMainMenuPage>();
                        }

                    });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Errore in NotificationTapped: {ex}");
                }
            };
        }
    }
}
