namespace Netflix_Projekt_2sem
{
    // Klassen repræsenterer forbindelsen mellem en bruger og en serie
    public class UserSeries
    {
        // Primærnøglen for brugerens serie
        public int UserSeriesId { get; set; }

        // ID på den bruger, der har tilføjet serien
        public int UserId { get; set; }

        // ID på den serie, brugeren har tilføjet
        public int SeriesId { get; set; }

        // Serien får som standard status "WantToWatch"
        public string Status { get; set; } = "WantToWatch";

        // Datoen, hvor serien blev tilføjet
        public DateTime DateAdded { get; set; }
    }
}