using Microsoft.Extensions.DependencyInjection;

namespace ReadingTracker_GD
{
    public partial class App : Application
    {
        public static HttpClient http { get; } = new HttpClient();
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