using Android.Media;
using ReadingTracker_GD.Views;

namespace ReadingTracker_GD
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            //register nav route for search result detail page
            Routing.RegisterRoute("resultdetail", typeof(SearchResultDetailPage));
            //register nav route for editing a book
            Routing.RegisterRoute("bookedit", typeof(BookEditPage));
            //register nav route for setting page
            Routing.RegisterRoute("settings", typeof(SettingsPage));
        }
    }
}
