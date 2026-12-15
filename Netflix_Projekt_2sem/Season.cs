using System.ComponentModel.DataAnnotations;


namespace Netflix_Projekt_2sem
{
    public class Season
    {
        public int SeasonId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Sæsonnummeret skal være mindst 1.")]
        public int SeasonNumber { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Vælg en serie.")]
        public int SeriesId { get; set; }

        public Series? Series { get; set; }

        public List<Episode> Episodes { get; set; } = new List<Episode>();

        public Season()
        {
        }

        public Season(int seasonId, List<Episode> episodes)
        {
            SeasonId = seasonId;
            Episodes = episodes;
        }
    }
}
