using System.Text.Json;
using MusicMVC_MIST450sec1A4.Models;

namespace MusicMVC_MIST450sec1A4.Services
{
    public class NOAAWeatherService
    {
        private readonly HttpClient _httpClient;

        public NOAAWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "MusicRecommendations/1.0");
        }

        public async Task<WeatherData> GetWeatherAsync(string city)
        {
            string geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";

            var geoResponse = await _httpClient.GetStringAsync(geoUrl);
            using var geoDocument = JsonDocument.Parse(geoResponse);

            var results = geoDocument.RootElement.GetProperty("results");

            if (results.GetArrayLength() == 0)
            {
                throw new Exception("City not found. Please enter another city.");
            }

            double latitude = results[0].GetProperty("latitude").GetDouble();
            double longitude = results[0].GetProperty("longitude").GetDouble();

            string pointsUrl = $"https://api.weather.gov/points/{latitude},{longitude}";

            var pointsResponse = await _httpClient.GetStringAsync(pointsUrl);
            using var pointsDocument = JsonDocument.Parse(pointsResponse);

            string forecastUrl = pointsDocument.RootElement
                .GetProperty("properties")
                .GetProperty("forecast")
                .GetString();

            var forecastResponse = await _httpClient.GetStringAsync(forecastUrl);
            using var forecastDocument = JsonDocument.Parse(forecastResponse);

            var period = forecastDocument.RootElement
                .GetProperty("properties")
                .GetProperty("periods")[0];

            decimal temperature = period.GetProperty("temperature").GetDecimal();

            string temperatureUnit = period.GetProperty("temperatureUnit").GetString();

            string condition = period.GetProperty("shortForecast").GetString();

            string windSpeedText = period.GetProperty("windSpeed").GetString();

            decimal windSpeed = 0;

            if (windSpeedText != null)
            {
                string number = new string(windSpeedText
                    .TakeWhile(c => char.IsDigit(c) || c == '.')
                    .ToArray());

                decimal.TryParse(number, out windSpeed);
            }

            decimal? precipitation = null;

            if (period.TryGetProperty("probabilityOfPrecipitation", out var precipitationData)
                && precipitationData.ValueKind == JsonValueKind.Object
                && precipitationData.TryGetProperty("value", out var precipitationValue)
                && precipitationValue.ValueKind == JsonValueKind.Number)
            {
                precipitation = precipitationValue.GetDecimal();
            }

            DateTime forecastDate = period.GetProperty("startTime").GetDateTime();

            return new WeatherData
            {
                City = city,
                Temperature = temperature,
                TemperatureUnit = temperatureUnit,
                WindSpeed = windSpeed,
                WindSpeedUnit = "mph",
                PrecipitationProbability = precipitation,
                WeatherCondition = condition,
                ForecastDate = forecastDate
            };
        }
    }
}