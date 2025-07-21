using Foundation;

namespace PUC
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        //public override bool FinishedLaunching(UIKit.UIApplication app, NSDictionary options)
        //{
        //    // inizializza NativeMedia (solo se usi pop-over su iPad o popup)
        //    NativeMedia.Platform.Init(GetTopViewController);
        //    return base.FinishedLaunching(app, options);
        //}

        private static UIKit.UIViewController GetTopViewController()
        {
            var vc = UIKit.UIApplication.SharedApplication.KeyWindow?.RootViewController;
            if (vc is UIKit.UINavigationController nav) vc = nav.ViewControllers.Last();
            return vc!;
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
