namespace Netflix_Projekt_2sem
{
    public class Tag
    {
        public int TagId { get; set; }

        public string Name { get; set; }

        public int SeriesId { get; set; }

        public Series Series { get; set; }
    }
}
