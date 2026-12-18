using System.Text.Json.Serialization;

namespace ReadingTracker_GD.Models
{
    public class LibraryBook
    {
        public string OpenLibraryKey { get; set; } = "";
        public string Title { get; set; } = "";
        public string Authors { get; set; } = "";
        public int FirstPublishYear { get; set; }
        public int CoverId { get; set; }
        public string Status { get; set; } = "Want to Read";
        public int CurrentPage { get; set; }
        public int TotalPage { get; set; }
        public int Rating { get; set; }
        public string Review { get; set; } = "";
        public DateTime DateAdded { get; set; } = DateTime.Now;
        public DateTime? DateStarted { get; set; }
        public DateTime? DateFinish { get; set; }
        public string CustomImageFile { get; set; } = "";

        [JsonIgnore]
        public string CoverUrl => CoverId > 0 ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg" : "";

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

        [JsonIgnore]
        public ImageSource? DisplayCover
        {
            get
            {
                string path = CustomImagePath;
                if (path != "" && File.Exists(path))
                    return ImageSource.FromStream(() => File.OpenRead(path));

                if (CoverUrl != "")
                    return ImageSource.FromUri(new Uri(CoverUrl));

                return null;
            }
        }

        [JsonIgnore]
        public double ProgressFraction
        {
            get
            {
                if (TotalPage <= 0)
                    return 0;
                return Math.Min(1.0, (double)CurrentPage / TotalPage);
            }
        }

        [JsonIgnore]
        public bool ShowProgress => Status == "Currently Reading" && TotalPage > 0;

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

        [JsonIgnore]
        public string RatingText => Rating > 0 ? $"Rating: {Rating}/5" : "Not rated";

        /* [JsonIgnore]
         public double CoverWidth
         {
             get
             {
                 if (App.Settings.CoverSize == "Small")
                     return 48;
                 if (App.Settings.CoverSize == "Large")
                     return 96;
                 return 64;

             }
         }

        [JsonIgnore]
        public double CoverHeight => CoverWidth * 1.5;*/

        public void SetStatus(string newStatus)
        {
            Status = newStatus;
            if (newStatus == "Want to Read")
            {
                DateStarted = null;
                DateFinish = null;
            }
            else if (newStatus == "Currently Reading")
            {
                if (DateStarted == null)
                    DateStarted = DateTime.Now;
                DateFinish = null;
            }
            else if (newStatus == "Completed")
            {
                if (DateStarted == null)
                    DateStarted = DateTime.Now;
                if (DateFinish == null)
                    DateFinish = DateTime.Now;
                if (TotalPage > 0)
                    CurrentPage = TotalPage;
            }
        }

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
