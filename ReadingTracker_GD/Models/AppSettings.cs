
namespace ReadingTracker_GD.Models
{
    // users settigns, small values are stored with preferences 
    public class AppSettings
    {
        //Theme applied with ApplyTheme
        public string Theme { get; set; } = "System";
        // start sort order of library page
        public string DefaultSort { get; set; } = "Title";
        //start status filter of library page
        public string DefaultFilter { get; set; } = "All";
       
        public string CoverSize { get; set; } = "Medium";
        //animations check here first
        public bool AnimationsEnabled { get; set; } = true;
    

    //reads saved values 2nd argument is whats used on first run of app
        public void Load()
        {
            Theme = Preferences.Default.Get("Theme", "System");
            DefaultSort = Preferences.Default.Get("DefaultSort", "Title");
            DefaultFilter = Preferences.Default.Get("DefaultFilter", "All");
            CoverSize = Preferences.Default.Get("CoverSize", "Medium");
            AnimationsEnabled = Preferences.Default.Get("AnimationsEnabled", true);
        }

        //writes values so remembered after restart
        public void Save()
        {
            Preferences.Default.Set("Theme", Theme);
            Preferences.Default.Set("DefaultSort", DefaultSort);
            Preferences.Default.Set("DefaultFilter", DefaultFilter);
            Preferences.Default.Set("CoverSize", CoverSize);
            Preferences.Default.Set("AnimationsEnabled", AnimationsEnabled);
        }

        //seperate copy 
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

       //copies values into existing object used on Save as other classes hold
       //reference to same object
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
