using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;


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
            var window = Window;
            //check if window exists
            if (window == null)
                return;

            var decorView = window.DecorView;
            //check decor view exists
            if (decorView == null)
                return;

            bool isDark = App.Settings.Theme == "Dark";

            //set status bar icon colour
            WindowInsetsControllerCompat? controller = WindowCompat.GetInsetsController(window, decorView);

            if (controller != null)
            {
                controller.AppearanceLightStatusBars = !isDark;
            }

            if (!OperatingSystem.IsAndroidVersionAtLeast(35))
            {
                if (isDark)
                {
                    window.SetStatusBarColor(Android.Graphics.Color.ParseColor("#17212B"));
                }
                else
                {
                    window.SetStatusBarColor(Android.Graphics.Color.ParseColor("#FFF8F2"));
                }
            }
        }
    }
}

