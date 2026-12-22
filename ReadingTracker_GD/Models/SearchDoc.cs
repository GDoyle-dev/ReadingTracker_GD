using System.Text.Json.Serialization;

namespace ReadingTracker_GD.Models
{
    //one book returned by api. All fields nullable api leaves out if it has no data
    //mising field won't crash app
    public class SearchDoc
    {
        //[JsonPropertyName]maps json name to c# name

        //open library id for book stop duplicates
        [JsonPropertyName("key")]
        public string? Key { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        //list as book can have multiple authors
        [JsonPropertyName("author_name")]
        public List<string>? AuthorName { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        //number used to build cover image address
        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }

        [JsonPropertyName("edition_count")]
        public int? EditionCount { get; set; }

        [JsonPropertyName("number_of_pages_median")]
        public int? NumberofPagesMedian { get; set; }


        //book title or untitled if missing or blank
        [JsonIgnore]
        public string DisplayTitle
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Title))
                    return "Untitled";
                return Title;
            }
        }

        //authors joined with , or unknown if none
        [JsonIgnore]
        public string DisplayAuthors
        {
            get
            {
                if (AuthorName != null && AuthorName.Count > 0)
                    return string.Join(", ", AuthorName);
                return "Unknown author";
            }
        }

        
        [JsonIgnore]
        public string DisplayYear
        {
            get
            {
                //ToString() won't be null as already checked
                if (FirstPublishYear != null)
                    return FirstPublishYear.ToString()!;
                return "Year unknown";
            }
        }

        [JsonIgnore]
        public string DisplayEditions
        {
            get
            {
                if (EditionCount != null)
                    return $"Editions: {EditionCount}";
                return "Editions: unknown";
            }
        }

        //built from cover id or null if book has no cover
        [JsonIgnore]
        public string? CoverUrl
        {
            get
            {
                if (CoverId != null)
                    return $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg";
                return null;
            }
        }

        [JsonIgnore]
        public string DisplayPages
        {
            get
            {
                if (NumberofPagesMedian != null)
                    return $"Pages; about {NumberofPagesMedian}";
                return "Pages: unknown";
            }
        }
    }
}
