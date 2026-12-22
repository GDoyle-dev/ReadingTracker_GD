using System.Diagnostics;
using System.Text.Json;
using ReadingTracker_GD.Models;
namespace ReadingTracker_GD.Services
{
    public class LibraryService
    {
        // Json settings making saved file easier to read
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };
        //tracks if library has already been loaded
        private bool _loaded = false;

        //stores books currently in user library
        public List<LibraryBook> Books { get; private set; } = new List<LibraryBook>();

        //gets the location of where json file is stored
        private string FilePath
        {
            get { return Path.Combine(FileSystem.Current.AppDataDirectory, "library.json"); }
        }

        
        //loads library only if it hasn't loaded already
        public async Task EnsureLoadedAsync()
        {
            if (_loaded)
                return;
            await LoadAsync();
            _loaded = true;
        }

        //reads the saved books from the json file
        public async Task LoadAsync()
        {
            //start with an empty list before loading saved books
            Books = new List<LibraryBook>();

            //if file doesn't exist yet there are no books to load
            if (!File.Exists(FilePath))
                return;

            try
            {
                //read json file and convert back into list of books
                string json = await File.ReadAllTextAsync(FilePath);
                List<LibraryBook>? loaded = JsonSerializer.Deserialize<List<LibraryBook>>(json);
                //only replace current list if it contains valid data
                if (loaded != null)
                    Books = loaded;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        //saves current library to json file
        public async Task SaveAsync()
        {
            try
            {
                //convert list to json format
                string json = JsonSerializer.Serialize(Books, _options);
                //write json data to file
                await File.WriteAllTextAsync(FilePath, json);

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        //find book using open library key
        public LibraryBook? Find(string key)
        {
            foreach (LibraryBook book in Books)
            {
                //return book if key matches search
                if (book.OpenLibraryKey == key)
                    return book;
            }
            //return null if no matching book is found
            return null;
        }

        //adds a book to library and saves updated list
        public async Task AddAsync(LibraryBook book)
        {
            Books.Add(book);
            await SaveAsync();
        }
        //remove a book from library and save updated list
        public async Task RemoveAsync(LibraryBook book)
        {
            Books.Remove(book);
            await SaveAsync();
        }
    }
}
