using ReadingTracker_GD.Views;

namespace ReadingTracker_GD
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("resultdetail", typeof(SearchResultDetailPage));
            Routing.RegisterRoute("bookedit", typeof(BookEditPage));
            Routing.RegisterRoute("settings", typeof(SettingsPage));
        }
    }
}
