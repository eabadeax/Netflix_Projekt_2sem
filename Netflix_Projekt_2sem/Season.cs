
namespace Netflix_Projekt_2sem
{
    public class Season
    {
        public int SeasonId { get; set; }

        public int SeasonNumber { get; set; }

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
