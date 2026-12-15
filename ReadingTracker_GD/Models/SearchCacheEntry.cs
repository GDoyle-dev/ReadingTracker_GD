using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker_GD.Models
{
    internal class SearchCacheEntry
    {
        public string Query { get; set; } = "";
        public DateTime Saved { get; set; } = DateTime.Now;
        public List<SearchDoc> Results { get; set; } = new List<SearchDoc>();
    }
}
