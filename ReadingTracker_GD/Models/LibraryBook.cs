using System.Text.Json.Serialization;

namespace ReadingTracker_GD.Models
{
    // one book in user's personal library
    
    public class LibraryBook
    {
       //ID from open library, stops book being added twice
        public string OpenLibraryKey { get; set; } = "";
        public string Title { get; set; } = "";
        public string Authors { get; set; } = "";
        //0 means unknown
        public int FirstPublishYear { get; set; }
        //open library coverID, 0 means no cover
        public int CoverId { get; set; }
        //matches picker items
        public string Status { get; set; } = "Want to Read";
        public int CurrentPage { get; set; }
        public int TotalPage { get; set; }
        public int Rating { get; set; }
        public string Review { get; set; } = "";
        public DateTime DateAdded { get; set; } = DateTime.Now;
        //useed only when a book reaches this stage
        public DateTime? DateStarted { get; set; }
        public DateTime? DateFinish { get; set; }
        //saves the file name of user own cover 
        public string CustomImageFile { get; set; } = "";

        //[JsonIgnore] prevents calculated properties being saved to library.json
        
        //online cover address
        [JsonIgnore]
        public string CoverUrl => CoverId > 0 ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg" : "";

        //full path of user cover
        [JsonIgnore]
        public string CustomImagePath
        {
            get
            {
                if (CustomImageFile == "")
                    return "";
                return Path.Combine(FileSystem.Current.AppDataDirectory, CustomImageFile);
            }
        }

        //image screens should show user cover/ open library/ nothing
        [JsonIgnore]
        public ImageSource? DisplayCover
        {
            get
            {
                string path = CustomImagePath;
                if (path != "" && File.Exists(path))
                {
                    byte[] imagebytes = File.ReadAllBytes(path);
                    return ImageSource.FromStream(() => File.OpenRead(path));
                }
                if (CoverUrl != "")
                    return ImageSource.FromUri(new Uri(CoverUrl));

                return null;
            }
        }
        
        //read progress used by ProgressBar
        [JsonIgnore]
        public double ProgressFraction
        {
            get
            {
                if (TotalPage <= 0)
                   //no division by 0
                    return 0;
                //caps to 100%
                return Math.Min(1.0, (double)CurrentPage / TotalPage);
            }
        }

        // only shows progress bar for books with known length and being read
        [JsonIgnore]
        public bool ShowProgress => Status == "Currently Reading" && TotalPage > 0;

        //progress while reading / status
        [JsonIgnore]
        public string StatusLine
        {
            get
            {
                if (ShowProgress)
                    return $"Reading: page {CurrentPage} of {TotalPage} ({ProgressFraction * 100:F0}%)";
                return Status;
            }
        }

        //user rating out of 5 / not rated
        [JsonIgnore]
        public string RatingText => Rating > 0 ? $"Rating: {Rating}/5" : "Not rated";

        //cover size from settings changes library list visibly 
        [JsonIgnore]
         public double CoverWidth
         {
             get
             {
                 if (App.Settings.CoverSize == "Small")
                     return 48;
                 if (App.Settings.CoverSize == "Large")
                     return 96;
                 return 64; //medium is default

             }
         }

        //Height is ratio of witdth 1:1.5
        [JsonIgnore]
        public double CoverHeight => CoverWidth * 1.5;


        //changes status and keeps date consistent stats rely on DateFinish
        public void SetStatus(string newStatus)
        {
            Status = newStatus;
            if (newStatus == "Want to Read")
            {
                //moved back to start clears both dates
                DateStarted = null;
                DateFinish = null;
            }
            else if (newStatus == "Currently Reading")
            {
                if (DateStarted == null)
                    //only sets the first time
                    DateStarted = DateTime.Now;
                DateFinish = null; // no longer finished
            }
            else if (newStatus == "Completed")
            {
                if (DateStarted == null)
                    DateStarted = DateTime.Now;
                if (DateFinish == null)
                    DateFinish = DateTime.Now;
                if (TotalPage > 0)
                    CurrentPage = TotalPage; // finihed book is on last page
            }
        }

        //make copy of book edit page works on copy so cancel and back button leave original alone
        public LibraryBook Clone()
        {
            return new LibraryBook
            {
                OpenLibraryKey = OpenLibraryKey,
                Title = Title,
                Authors = Authors,
                FirstPublishYear = FirstPublishYear,
                CoverId = CoverId,
                Status = Status,
                CurrentPage = CurrentPage,
                TotalPage = TotalPage,
                Rating = Rating,
                Review = Review,
                DateAdded = DateAdded,
                DateStarted = DateStarted,
                DateFinish = DateFinish,
                CustomImageFile = CustomImageFile
            };
        }

        //copies edited values back into this book every page holding this book see changes
        public void CopyFrom(LibraryBook other)
        {
            Title = other.Title;
            Authors = other.Authors;
            FirstPublishYear = other.FirstPublishYear;
            CoverId = other.CoverId;
            Status = other.Status;
            CurrentPage = other.CurrentPage;
            TotalPage = other.TotalPage;
            Rating = other.Rating;
            Review = other.Review;
            DateAdded = other.DateAdded;
            DateStarted = other.DateStarted;
            DateFinish = other.DateFinish;
            CustomImageFile = other.CustomImageFile;
        }
    }
}
