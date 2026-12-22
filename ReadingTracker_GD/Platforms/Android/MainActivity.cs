using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Graphics;
using System.Data;


namespace ReadingTracker_GD
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            UpdateStatusBar();
        }

        public void UpdateStatusBar()
        {
            if (Window == null)
                return;

            if (App.Settings.Theme == "Dark")
            {
                //dark theme status bar
                Window?.SetStatusBarColor(Android.Graphics.Color.ParseColor("#17212B"));

                Window.InsetsController?.SetSystemBarsAppearance(0, (int)Android.Views.WindowInsetsControllerAppearance.LightStatusBars);
            }
            else
            {
                Window?.SetStatusBarColor(Android.Graphics.Color.ParseColor("#FFF8F2"));

                Window.InsetsController?.SetSystemBarsAppearance((int)Android.Views.WindowInsetsControllerAppearance.LightStatusBars, Android.Views.WindowInsetsControllerAppearance.LightStatusBars);
            }
        }
    }
}
