using ReadingTracker_GD.Models;
using ReadingTracker_GD.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReadingTracker_GD.ViewModels
{
    public class SearchViewModel : INotifyPropertyChanged
    {
        //create instance of BookSearch Service to retrieve books
        private readonly BookSearchService _search = new BookSearchService();
        //store text entered by user
        private string _query = "";
        //track if search is currently running
        private bool _isBusy;
        //store message displayed to user
        private string _message = "";

        //store search results displayed on search page
        public ObservableCollection<SearchDoc> Results { get; } = new();
        //command that starts a book search triggered by interface
        public Command SearchCommand { get; }

        public SearchViewModel()
        {
            //connects search command to SearchAsync method
            SearchCommand = new Command(async () => await SearchAsync());
        }

        //get set search query
        public string Query
        {
            get => _query;
            set
            {
                //doesn't update if value not change
                if (_query == value)
                    return;
                _query = value;
                OnPropertyChanged();
            }
        }

        //get set whether search is currently running
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy == value)
                    return;
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        //get set message displayed on search page
        public string Message
        {
            get => _message;
            set
            {
                if (_message == value)
                    return;
                _message = value;
                OnPropertyChanged();
                //updates interface when message changes
                OnPropertyChanged(nameof(HasMessage));
            }
        }

        //returns true if message to display
        public bool HasMessage => !string.IsNullOrEmpty(Message);


        //search for books using title entered
        private async Task SearchAsync()
        {
            //prevents another search while one is running
            if (IsBusy)
                return;

            //prevents any extra spaces from query
            string q = (Query ?? "").Trim();
            //display message if search field empty
            if (q == "")
            {
                Message = "Type a title to search";
                return;
            }
            try
            {
                //mark search as active, clear previous result & messages
                IsBusy = true;
                Message = "";
                Results.Clear();

                //retrieve matching books from BookSearchService
                List<SearchDoc> docs = await _search.SearchByTitleAsync(q);
                //add returned book to results collection
                foreach (SearchDoc doc in docs)
                    Results.Add(doc);

                //display message if no mathces
                if (docs.Count == 0)
                    Message = $"No books found for \"{q}\".";

                //let user know if results from cache
                if (docs.Count > 0 && _search.LastResultFromCache)
                    Message = $"Showing cached results for \"{q}\".";

            }
            catch (Exception)
            {
                //display error message if search fails
                Message = "Could not retrieve books.";
            }
            finally
            {
                //mark search finished
                IsBusy = false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
