using System.ComponentModel.DataAnnotations;

namespace Netflix_Projekt_2sem
{
    public class Episode
    {
        public int EpisodeId { get; set; }

        [Required(ErrorMessage = "Indtast episodens titel.")]
        [StringLength(255, ErrorMessage = "Titlen må højst være 255 tegn.")]
        public string Title { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Episodenummeret skal være mindst 1.")]
        public int EpisodeNumber { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Vælg en sæson.")]
        public int SeasonId { get; set; }

        public Season? Season { get; set; }

        [Required(ErrorMessage = "Indtast episodens beskrivelse.")]
        [StringLength(255, ErrorMessage = "Beskrivelsen må højst være 255 tegn.")]
        public string Description { get; set; }
    }
}