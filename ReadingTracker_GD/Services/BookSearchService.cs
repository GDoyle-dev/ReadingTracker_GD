using System.Text.Json;
using ReadingTracker_GD.Models;
using System.Diagnostics;

namespace ReadingTracker_GD.Services
{
    internal class BookSearchService
    {
        private const string Fields = "key,title,author_name,first_publish_year,cover_i,edition_count";
        private const int MaxCacheEntries = 50;
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };

        private List<SearchCacheEntry> _cache = new List<SearchCacheEntry>();
        private bool _cacheLoaded = false;

        public bool LastResultFromCache { get; private set; }

        private string CachePath
        {
            get { return Path.Combine(FileSystem.Current.AppDataDirectory, "search_cache.json"); }
        }

        public async Task<List<SearchDoc>> SearchByTitleAsync(string title)
        {
            await LoadCacheAsync();
            LastResultFromCache = false;

            string key = title.Trim().ToLower();
            SearchCacheEntry? cached = FindEntry(key);

            if(cached != null && (DateTime.Now - cached.Saved).TotalDays < 7)
            {
                LastResultFromCache = true;
                return cached.Results;
            }

            try
            {
                string url = $"https://openlibrary.org/search.json?title={Uri.EscapeDataString(title)}&fields={Fields}&limit=20";

                using var response = await new HttpClient().GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                SearchResponse? data = JsonSerializer.Deserialize<SearchResponse>(json);

                List<SearchDoc> docs = new List<SearchDoc>();
                if(data != null  && data.Docs != null)
                    docs = data.Docs;

                if (docs.Count > 0)
                    await StoreAsync(key, docs);

                return docs;
            }
            catch (Exception)
            {
                if(cached != null)
                {
                    LastResultFromCache = true;
                    return cached.Results;
                }
                throw;
            }
        }

        private SearchCacheEntry? FindEntry(string key)
        {
            foreach (SearchCacheEntry entry in _cache)
            {
                if (entry.Query == key)
                    return entry;
            }
            return null;
        }

        private async Task LoadCacheAsync()
        {
            if (_cacheLoaded)
                return;
            _cacheLoaded = true;

            if(!File.Exists(CachePath))
                return;

            try
            {
                string json = await File.ReadAllTextAsync(CachePath);
                List<SearchCacheEntry>? loaded = JsonSerializer.Deserialize<List<SearchCacheEntry>>(json);
                if (loaded != null)
                    _cache = loaded;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private async Task StoreAsync(string key, List<SearchDoc> docs)
        {
            SearchCacheEntry? old= FindEntry(key);
            if (old != null)
                _cache.Remove(old);

            _cache.Insert(0, new SearchCacheEntry { Query = key, Saved = DateTime.Now, Results = docs });

            while (_cache.Count > MaxCacheEntries)
                _cache.RemoveAt(_cache.Count - 1);

            try
            {
                string json = JsonSerializer.Serialize(_cache, _options);
                await File.WriteAllTextAsync(CachePath, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

    }
}
