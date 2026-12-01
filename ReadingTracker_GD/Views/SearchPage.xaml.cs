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


    }
}
