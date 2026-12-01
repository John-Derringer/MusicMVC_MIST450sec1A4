using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicMVC_MIST450sec1A4.Data;
using MusicMVC_MIST450sec1A4.Models;
using MusicMVC_MIST450sec1A4.Services;

namespace MusicMVC_MIST450sec1A4.Controllers
{
    public class RecommendationsController : Controller
    {
        private readonly MusicDbContext _context;
        private readonly NOAAWeatherService _weatherService;
        private readonly MusicRecommendationsService _musicService;

        public RecommendationsController(
            MusicDbContext context,
            NOAAWeatherService weatherService,
            MusicRecommendationsService musicService)
        {
            _context = context;
            _weatherService = weatherService;
            _musicService = musicService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Results(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                ModelState.AddModelError("", "Please enter a city.");
                return View("Index");
            }

            try
            {
                WeatherData weather = await _weatherService.GetWeatherAsync(city);

                List<string> genres = _musicService.GetRecommendedGenres(weather);

                List<string> moods = _musicService.GetRecommendedMoods(weather);

                List<Song> songs = await _context.Songs
                    .Where(s => genres.Contains(s.Genre) && moods.Contains(s.Mood))
                    .ToListAsync();

                RecommendationViewModel viewModel = new RecommendationViewModel
                {
                    Weather = weather,
                    RecommendedGenres = genres,
                    RecommendedSongs = songs,
                    SelectedCity = city
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Unable to retrieve weather information. Please check the city and try again.");
                return View("Index");
            }
        }
    }
}