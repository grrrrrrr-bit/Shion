using System;
using System.Collections.Generic;
using System.Linq;

namespace RaceLog
{
    public static class RaceQuery
    {
        public const string AllTracksOption = "Все трассы";

        public static List<RaceResult> Apply(List<RaceResult> all, string text, string track)
        {
            if (all == null) return new List<RaceResult>();
            string query = (text ?? string.Empty).Trim();
            IEnumerable<RaceResult> filtered = all;
            if (!string.IsNullOrEmpty(query))
                filtered = filtered.Where(r => r.Driver != null && r.Driver.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            if (!string.IsNullOrWhiteSpace(track) && track != AllTracksOption)
                filtered = filtered.Where(r => r.Track == track);
            return filtered.OrderBy(r => r.Id).ToList();
        }
    }
}
