using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.ViewModels
{
    public class LibraryViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<LibraryBook> _books = new();
        private string _searchText = "";
        private string _statusFilter = "All";
        private string _sortBy = "Title";

        public Command<string> SortCommand { get; }

        public LibraryViewModel()
        {
            SortCommand = new Command<string>(SetSort);
        }

        public ObservableCollection<LibraryBook> Books
        {
            get => _books;
            set
            {
                _books = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public bool IsEmpty => Books.Count == 0;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value)
                    return;
                _searchText = value;
                OnPropertyChanged();
                Refresh();
            }
        }

        public string StatusFilter
        {
            get => _statusFilter;
            set
            {
                if (_statusFilter == value)
                    return;
                _statusFilter = value;
                OnPropertyChanged();
                Refresh();
            }
        }

        public void ApplyDefaults()
        {
            _sortBy = App.Settings.DefaultSort;
            StatusFilter = App.Settings.DefaultStatusFilter;
        }

        private void SetSort(string sortBy)
        {
            _sortBy = sortBy;
            Refresh();
        }

        public void Refresh()
        {
            List<LibraryBook> filtered = new List<LibraryBook>();
            string text = (SearchText ?? "").Trim().ToLower();

            foreach (LibraryBook book in App.Library.Books)
            {
                if (StatusFilter != "All" && book.Status != StatusFilter)
                    continue;

                if (text != "" && !book.Title.ToLower().Contains(text) && !book.Authors.ToLower().Contains(text))
                    continue;

                filtered.Add(book);
            }

            IEnumerable<LibraryBook> sorted;
            switch (_sortBy)
            {
                case "Author":
                    sorted = filtered.OrderBy(b => b.Authors);
                    break;
                case "Rating":
                    sorted = filtered.OrderByDescending(b => b.Rating);
                    break;
                case "Added":
                    sorted = filtered.OrderByDescending(b => b.DateAdded);
                    break;
                default:
                    sorted = filtered.OrderBy(b => b.Title);
                    break;
            }

            Books = new ObservableCollection<LibraryBook>(sorted);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

