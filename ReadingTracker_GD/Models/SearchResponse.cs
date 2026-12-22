using System.Text.Json.Serialization;

namespace ReadingTracker_GD.Models
{
    public class SearchResponse
    {
        // outer wrapper of open library search response JsonSerializer fills it in

        //total num of mathces on the server
        [JsonPropertyName("numFound")]
        public int NumFound { get; set; }

        //List of books nullable in case field is missing from response
        [JsonPropertyName("docs")]
        public List<SearchDoc>? Docs { get; set; }
    }
}
