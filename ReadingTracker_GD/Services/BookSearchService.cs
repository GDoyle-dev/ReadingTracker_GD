using System.Text.Json;
using ReadingTracker_GD.Models;
using System.Diagnostics;

namespace ReadingTracker_GD.Services
{
    //talks to api and keeps cache of past search, viewmodel and pages never directly deal with urls files or JSON
    public class BookSearchService
    {
       //only requests the api for fields app uses
        private const string Fields = "key,title,author_name,first_publish_year,cover_i,edition_count,number_of_pages_median";
        //sets max size for cache file
        private const int MaxCacheEntries = 50;
        //created once not on every save
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };

        private List<SearchCacheEntry> _cache = new List<SearchCacheEntry>();
        //cache file is read once
        private bool _cacheLoaded = false;
        //viewmodel reads from this for ssaved results instead of live ones
        public bool LastResultFromCache { get; private set; }

        //cache lives in app data folder
        private string CachePath
        {
            get { return Path.Combine(FileSystem.Current.AppDataDirectory, "search_cache_v2.json"); }
        }

        //search by title uses saved result if less than 7 days or call api and save
        public async Task<List<SearchDoc>> SearchByTitleAsync(string title)
        {
            await LoadCacheAsync();
            LastResultFromCache = false;
            //trim and lower case to share one cache entry
            string key = title.Trim().ToLower();
            SearchCacheEntry? cached = FindEntry(key);

            //recent search is reused
            if(cached != null && (DateTime.Now - cached.Saved).TotalDays < 7)
            {
                LastResultFromCache = true;
                return cached.Results;
            }

            try
            {
                //EscapeDataString makes spaces and symbols safe inside url
                string url = $"https://openlibrary.org/search.json?title={Uri.EscapeDataString(title)}&fields={Fields}&limit=20";

                //app.http is shared HttpClient
                using var response = await App.http.GetAsync(url);
                //throws if server returns error code
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                SearchResponse? data = JsonSerializer.Deserialize<SearchResponse>(json);

                //Deserialize can return null and docs can be missing fall back to empty list
                List<SearchDoc> docs = new List<SearchDoc>();
                if(data != null  && data.Docs != null)
                    docs = data.Docs;

                //Don't cache empty results, typos not remembered
                if (docs.Count > 0)
                    await StoreAsync(key, docs);

                return docs;
            }
            catch (Exception)
            {
                //request failed older save is loaded
                if(cached != null)
                {
                    LastResultFromCache = true;
                    return cached.Results;
                }
                throw;  //nothing saved viewmodel shows error
            }
        }

        //looks for saved search or return null
        private SearchCacheEntry? FindEntry(string key)
        {
            foreach (SearchCacheEntry entry in _cache)
            {
                if (entry.Query == key)
                    return entry;
            }
            return null;
        }

        //reads search_cache.json first time needed
        private async Task LoadCacheAsync()
        {
            if (_cacheLoaded)
                return;
            _cacheLoaded = true;

            if(!File.Exists(CachePath))
                return;  //first run nothing is saved yet

            try
            {
                string json = await File.ReadAllTextAsync(CachePath);
                List<SearchCacheEntry>? loaded = JsonSerializer.Deserialize<List<SearchCacheEntry>>(json);
                if (loaded != null)
                    _cache = loaded;
            }
            catch (Exception ex)
            {
               //damaged cache file is logged but continues with empty cache
                Debug.WriteLine(ex.Message);
            }
        }

        //adds search to the front of cache and save file
        private async Task StoreAsync(string key, List<SearchDoc> docs)
        {
            //replace an older entry for the same search
            SearchCacheEntry? old= FindEntry(key);
            if (old != null)
                _cache.Remove(old);

            _cache.Insert(0, new SearchCacheEntry { Query = key, Saved = DateTime.Now, Results = docs });

            //removes the oldesst entries when greater than 50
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
