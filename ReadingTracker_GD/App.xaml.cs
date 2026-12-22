using ReadingTracker_GD.Models;
using ReadingTracker_GD.Services;
namespace ReadingTracker_GD
{
    public partial class App : Application
    {
        //create shared HttpClient for making requests to online services
        public static HttpClient http { get; } = new HttpClient();
        //creates shared LibraryService to manage user books
        public static LibraryService Library { get; } = new LibraryService();
        // store app setting to access throughout app
        public static AppSettings Settings { get; } = new AppSettings();
        //tracks when app settings have changed
        public static int SettingsVersion { get; set; } = 0;


        public App()
        {
            InitializeComponent();
            //set max time allowed for HTTP request
            http.Timeout = TimeSpan.FromSeconds(15);
            //IDs the app when making request to online service
            http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0");
            //loads saved app settings when app starts
            Settings.Load();
            //applies saved theme when app starts
            ApplyTheme();
        }

        //apply selected light dark system theme
        public static void ApplyTheme()
        {
            //check if app is available before changing theme
            if (Application.Current == null)
                return;

            if (Settings.Theme == "Light")
                Application.Current.UserAppTheme = AppTheme.Light;
            else if (Settings.Theme == "Dark")
                Application.Current.UserAppTheme = AppTheme.Dark;
            else
                Application.Current.UserAppTheme = AppTheme.Unspecified;

            //update android status bar
#if ANDROID
            if (Platform.CurrentActivity is MainActivity activity)
            {
                activity.UpdateStatusBar();
            }
#endif
        }

        //creates main app window and displays the AppShell
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}