using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.ViewModels
{
    public class LibraryViewModel : INotifyPropertyChanged
    {
        //stores the books currently displayed in library
        private ObservableCollection<LibraryBook> _books = new();
        //stores text entered into search bar
        private string _searchText = "";
        //store selected staus filter
        private string _statusFilter = "All";
        //store sorting option
        private string _sortBy = "Title";

        //command used by interface to change how books are sorted
        public Command<string> SortCommand { get; }

        public LibraryViewModel()
        {
            //connects sort command to SetSort method
            SortCommand = new Command<string>(SetSort);
        }

        //collection of books displayed on library page
        public ObservableCollection<LibraryBook> Books
        {
            get => _books;
            set
            {
                _books = value;
                //notifies interface that book collection has changed
                OnPropertyChanged();
                //updates interface if library is empty
                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        //returns true if there are no books in displayed collection
        public bool IsEmpty => Books.Count == 0;

        //gets or sets the search text entered
        public string SearchText
        {
            get => _searchText;
            set
            {
                //avoids refreshing if search text hasn't changed
                if (_searchText == value)
                    return;
                _searchText = value;
                OnPropertyChanged();
                //updates the displayed books using new search text
                Refresh();
            }
        }

        //gets sets the selected book status filter
        public string StatusFilter
        {
            get => _statusFilter;
            set
            {
                //doesn't refresh if selected filter doesn't change
                if (_statusFilter == value)
                    return;
                _statusFilter = value;
                OnPropertyChanged();
                //updates using new filter
                Refresh();
            }
        }

        //applies the default sorting and filtering options from app settings
        public void ApplyDefaults()
        {
            _sortBy = App.Settings.DefaultSort;
            StatusFilter = App.Settings.DefaultFilter;
        }

        //changes sorting options refreshes displayed books
        private void SetSort(string sortBy)
        {
            _sortBy = sortBy;
            Refresh();
        }

        //filters & dorts books before displaying in library
        public void Refresh()
        {
            //creates temp list to store books that match filter
            List<LibraryBook> filtered = new List<LibraryBook>();
            //gets search text removes spaces and make lowercase
            string text = (SearchText ?? "").Trim().ToLower();

            //goes through every book stored in library
            foreach (LibraryBook book in App.Library.Books)
            {
                //skip books that dont match status
                if (StatusFilter != "All" && book.Status != StatusFilter)
                    continue;

                //skips books who dont match title or author
                if (text != "" && !book.Title.ToLower().Contains(text) && !book.Authors.ToLower().Contains(text))
                    continue;

                //adds the book if it passes both filters
                filtered.Add(book);
            }

            //store books after applying select sort options
            IEnumerable<LibraryBook> sorted;
            switch (_sortBy)
            {
                //sort books alaphabetically by author
                case "Author":
                    sorted = filtered.OrderBy(b => b.Authors);
                    break;
                //sort by highest rating
                case "Rating":
                    sorted = filtered.OrderByDescending(b => b.Rating);
                    break;
                //sort books by date added newest to oldest
                case "Added":
                    sorted = filtered.OrderByDescending(b => b.DateAdded);
                    break;
                //defaults sort by title
                default:
                    sorted = filtered.OrderBy(b => b.Title);
                    break;
            }

            // updates displayed collection with filter and sort books
            Books = new ObservableCollection<LibraryBook>(sorted);
        }

        //event to notify interface when property changes
        public event PropertyChangedEventHandler? PropertyChanged;

        //raises PropertyChangedEvent CallerMemberName auto uses name of calling property
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

