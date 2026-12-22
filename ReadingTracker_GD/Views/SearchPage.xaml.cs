using ReadingTracker_GD.Models;
using ReadingTracker_GD.ViewModels;

namespace ReadingTracker_GD.Views
{
    public partial class SearchPage : ContentPage
    {
        //store viewmodel to manage books search & results
        private SearchViewModel _viewmodel;

        public SearchPage()
        {
            InitializeComponent();
            //create SearchViewModel connect to page
            _viewmodel = new SearchViewModel();
            BindingContext = _viewmodel;
        }

        //open settings page when settings button clicked
        private async void Settings_Clicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("settings");
        }

        //handles when book is selected from search results
        private async void ResultsView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            //stops if no book selected
            if (e.CurrentSelection.Count == 0)
                return;

            //gets selected book from current selection
            SearchDoc? doc = e.CurrentSelection[0] as SearchDoc;
            if (doc != null)
            {
                //passes selected book to details page
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "Doc", doc }
                };
                //navs to book detail page
                await Shell.Current.GoToAsync("resultdetail", parameters);
            }
            //clear selection so book can be selected again
            ResultsView.SelectedItem = null;
        }

    }
}
