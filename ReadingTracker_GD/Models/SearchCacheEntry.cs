using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker_GD.Models
{
    //one saved search in search cache, results of successful search stored here
    //so same search can be answered without calling API again or offline
    public class SearchCacheEntry
    {
       //text of search
        public string Query { get; set; } = "";
        //when results are saved entry older than 7 days refetched
        public DateTime Saved { get; set; } = DateTime.Now;
        //books returned by search
        public List<SearchDoc> Results { get; set; } = new List<SearchDoc>();
    }
}
