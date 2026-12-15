using System.ComponentModel.DataAnnotations;

namespace Netflix_Projekt_2sem
{
    public class Series
    {

        public int SeriesId { get; set; }

        [Required(ErrorMessage = "Indtast seriens titel.")]
        [StringLength(255, ErrorMessage = "Titlen må højst være 255 tegn.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Indtast seriens beskrivelse.")]
        [StringLength(255, ErrorMessage = "Beskrivelsen må højst være 255 tegn.")]
        public string Description { get; set; }

        public DateTime ReleaseYear { get; set; }

        public string? Image { get; set; }

        //tilføjet startværdier til listerne
        public List<Tag> Tags { get; set; } = new List<Tag>();

        public List<Season> Seasons { get; set; } = new List<Season>();

        // NY Parameterløs constructor til Entity Framework
        public Series()
        {
        }

        // oprindelige constructor
        public Series(int seriesId, string title, string description, DateTime releaseYear, List<Tag> tags, List<Season> seasons)
        {
            SeriesId = seriesId;
            Title = title;
            Description = description;
            ReleaseYear = releaseYear;
            Tags = tags;
            Seasons = seasons;

        }
    }
}
