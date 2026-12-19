
namespace ReadingTracker_GD.Models
{
    public class AppSettings
    {
        public string Theme { get; set; } = "System";
        public string DefaultSort { get; set; } = "Title";
        public string DefaultFilter { get; set; } = "All";
        public string CoverSize { get; set; } = "Medium";
        public bool AnimationsEnabled { get; set; } = true;
    

    public void Load()
        {
            Theme = Preferences.Default.Get("Theme", "System");
            DefaultSort = Preferences.Default.Get("DefaultSort", "Title");
            DefaultFilter = Preferences.Default.Get("DefaultFilter", "All");
            CoverSize = Preferences.Default.Get("CoverSize", "Medium");
            AnimationsEnabled = Preferences.Default.Get("AnimationsEnabled", true);
        }

        public void Save()
        {
            Preferences.Default.Set("Theme", Theme);
            Preferences.Default.Set("DefaultSort", DefaultSort);
            Preferences.Default.Set("DefaultFilter", DefaultFilter);
            Preferences.Default.Set("CoverSize", CoverSize);
            Preferences.Default.Set("AnimationsEnabled", AnimationsEnabled);
        }

        public AppSettings Clone()
        {
            return new AppSettings
            {
                Theme = Theme,
                DefaultSort = DefaultSort,
                DefaultFilter = DefaultFilter,
                CoverSize = CoverSize,
                AnimationsEnabled = AnimationsEnabled
            };

        }

        public void CopyFrom(AppSettings other)
        {
            Theme = other.Theme;
            DefaultSort = other.DefaultSort;
            DefaultFilter = other.DefaultFilter;
            CoverSize = other.CoverSize;
            AnimationsEnabled = other.AnimationsEnabled;
        }
    }
}
