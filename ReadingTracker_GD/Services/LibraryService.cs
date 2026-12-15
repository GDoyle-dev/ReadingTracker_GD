using System.Diagnostics;
using System.Text.Json;
using ReadingTracker_GD.Models;
namespace ReadingTracker_GD.Services
{
    public class LibraryService
    {
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };
        private bool _loaded = false;

        public List<LibraryBook> Books { get; private set; } = new List<LibraryBook>();

        private string FilePath
        {
            get { return Path.Combine(FileSystem.Current.AppDataDirectory, "library.json"); }
        }

        public async Task EnsureLoadedAsync()
        {
            if (_loaded)
                return;
            await LoadAsync();
            _loaded = true;
        }

        public async Task LoadAsync()
        {
            Books = new List<LibraryBook>();

            if (!File.Exists(FilePath))
                return;

            try
            {
                string json = await File.ReadAllTextAsync(FilePath);
                List<LibraryBook>? loaded = JsonSerializer.Deserialize<List<LibraryBook>>(json);
                if (loaded != null)
                    Books = loaded;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public async Task SaveAsync()
        {
            try
            {
                string json = JsonSerializer.Serialize(Books, _options);
                await File.WriteAllTextAsync(FilePath, json);

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public LibraryBook? Find(string key)
        {
            foreach (LibraryBook book in Books)
            {
                if (book.OpenLibraryKey == key)
                    return book;
            }
            return null;
        }

        public async Task AddAsync(LibraryBook book)
        {
            Books.Add(book);
            await SaveAsync();
        }
        public async Task RemoveAsync(LibraryBook book)
        {
            Books.Remove(book);
            await SaveAsync();
        }
    }
}
