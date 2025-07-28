using Android.App;
using Android.Runtime;
using PUC.MVVM.Utilities;

namespace PUC.Platforms.Android
{
    [Application]
    [MetaData("com.google.android.maps.v2.API_KEY",
            Value = Constants.MapsSdkAndroid)]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
