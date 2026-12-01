using ReadingTracker_GD.Models;
using ReadingTracker_GD.Services;
namespace ReadingTracker_GD
{
    public partial class App : Application
    {
        public static HttpClient http { get; } = new HttpClient();

        public static LibraryService Library { get; } = new LibraryService();

       // public static Appsettings Settings { get; } = new Appsettings();
        public static int SettingsVersion { get; } = 0;


        public App()
        {
            InitializeComponent();
            http.Timeout = TimeSpan.FromSeconds(15);
            http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}