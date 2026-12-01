
using MusicMVC_MIST450sec1A4.Data;
using MusicMVC_MIST450sec1A4.Models;
using Microsoft.AspNetCore.Mvc;

namespace MusicMVC_MIST450sec1A4.Controllers
{
    public class SongController : Controller
    {
        private MusicDbContext _context;

        public SongController(MusicDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? searchTerm, string? artistName, string? genre, string? mood)
        {
            var songs = _context.Songs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                songs = songs.Where(s => s.Title.Contains(searchTerm) ||
                                         s.Album.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(artistName))
            {
                songs = songs.Where(s => s.Artist.Contains(artistName));
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                songs = songs.Where(s => s.Genre.Contains(genre));
            }

            if (!string.IsNullOrWhiteSpace(mood))
            {
                songs = songs.Where(s => s.Mood.Contains(mood));
            }

            ViewData["SearchTerm"] = searchTerm;
            ViewData["ArtistName"] = artistName;
            ViewData["Genre"] = genre;
            ViewData["Mood"] = mood;

            return View(songs.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Song songObj)
        {
            _context.Songs.Add(songObj);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var retrievedSong = _context.Songs.Find(id);

            return View(retrievedSong);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var retrievedSong = _context.Songs.Find(id);

            return View(retrievedSong);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("SongId,Title,Artist,Album,Genre,Mood,Duration,ReleaseYear")] Song updatedSong)
        {
            if (ModelState.IsValid)
            {
                _context.Songs.Update(updatedSong);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Song retrievedSong = _context.Songs.Find(id);

            return View(retrievedSong);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int id)
        {
            var song = _context.Songs.Find(id);

            if (song != null)
            {
                _context.Songs.Remove(song);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
