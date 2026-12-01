using System.Collections.Generic;

namespace MusicMVC_MIST450sec1A4.Models
{
    public class RecommendationViewModel
    {
        public WeatherData Weather { get; set; }

        public List<string> RecommendedGenres { get; set; }

        public List<Song> RecommendedSongs { get; set; }

        public string SelectedCity { get; set; }
    }
}