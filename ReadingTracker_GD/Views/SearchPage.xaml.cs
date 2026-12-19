using ReadingTracker_GD.Models;
using ReadingTracker_GD.ViewModels;

namespace ReadingTracker_GD.Views
{
    public partial class SearchPage : ContentPage
    {
        private SearchViewModel _viewmodel;

        public SearchPage()
        {
            InitializeComponent();
            _viewmodel = new SearchViewModel();
            BindingContext = _viewmodel;
        }

        private async void Settings_Clicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("settings");
        }

        private async void ResultsView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
                return;

            SearchDoc? doc = e.CurrentSelection[0] as SearchDoc;
            if (doc != null)
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "Doc", doc }
                };
                await Shell.Current.GoToAsync("resultdetail", parameters);
            }
            ResultsView.SelectedItem = null;
        }

    }
}
