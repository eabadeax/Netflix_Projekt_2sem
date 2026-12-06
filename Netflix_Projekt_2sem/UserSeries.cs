namespace Netflix_Projekt_2sem;
using System;
public class UserSeries
{
    
        public int UserSeriesId { get; set; }

        public int UserId { get; set; }

        public int SeriesId { get; set; }

        public string Status { get; set; } = "WantToWatch";

        public DateTime DateAdded { get; set; }
        
        public string Image { get; set; }
    }
    