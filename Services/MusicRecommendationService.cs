using MusicMVC_MIST450sec1A4.Models;

namespace MusicMVC_MIST450sec1A4.Services
{
    public class MusicRecommendationsService
    {
        public List<string> GetRecommendedGenres(WeatherData weather)
        {
            List<string> genres = new List<string>();

            string condition = weather.WeatherCondition.ToLower();

            if (condition.Contains("rain") || condition.Contains("drizzle"))
            {
                genres.Add("Pop");
                genres.Add("Rock");
            }
            else if (condition.Contains("snow"))
            {
                genres.Add("Country");
                genres.Add("Pop");
            }
            else if (condition.Contains("storm") || condition.Contains("thunder"))
            {
                genres.Add("Rock");
                genres.Add("Hip-Hop");
            }
            else if (condition.Contains("sun") || condition.Contains("clear"))
            {
                genres.Add("Pop");
                genres.Add("Country");
            }
            else if (condition.Contains("cloud") || condition.Contains("overcast"))
            {
                genres.Add("Pop");
                genres.Add("Rock");
            }
            else
            {
                genres.Add("Pop");
                genres.Add("Rock");
            }

            if (weather.Temperature >= 90)
            {
                genres.Add("Pop");
            }
            else if (weather.Temperature <= 32)
            {
                genres.Add("Country");
            }

            return genres.Distinct().ToList();
        }

        public List<string> GetRecommendedMoods(WeatherData weather)
        {
            string condition = weather.WeatherCondition.ToLower();

            if (condition.Contains("rain") ||
                condition.Contains("drizzle") ||
                condition.Contains("cloud") ||
                condition.Contains("overcast") ||
                condition.Contains("storm"))
            {
                return new List<string> { "Sad", "Relaxed" };
            }

            return new List<string> { "Upbeat", "Energetic" };
        }
    }
}