using ReadingTracker_GD.Models;
using ReadingTracker_GD.Services;
namespace ReadingTracker_GD
{
    public partial class App : Application
    {
        public static HttpClient http { get; } = new HttpClient();
        public static LibraryService Library { get; } = new LibraryService();
       public static AppSettings Settings { get; } = new AppSettings();
        public static int SettingsVersion { get; set; } = 0;


        public App()
        {
            InitializeComponent();
            http.Timeout = TimeSpan.FromSeconds(15);
            http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0");
            Settings.Load();
            ApplyTheme();
        }

        public static void ApplyTheme()
        {
            if (Application.Current == null)
                return;

            if (Settings.Theme == "Light")
                Application.Current.UserAppTheme = AppTheme.Light;
            else if (Settings.Theme == "Dark")
                Application.Current.UserAppTheme = AppTheme.Dark;
            else
                Application.Current.UserAppTheme = AppTheme.Unspecified;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}