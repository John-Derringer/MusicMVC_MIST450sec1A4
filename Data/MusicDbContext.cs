
using Microsoft.EntityFrameworkCore;
using MusicMVC_MIST450sec1A4.Models;

namespace MusicMVC_MIST450sec1A4.Data
{
    public class MusicDbContext : DbContext
    {
        public MusicDbContext(DbContextOptions<MusicDbContext> options) : base(options)
        {
        }

        public DbSet<Song> Songs { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Song>().HasData(

                new Song
                {
                    SongId = 1,
                    Title = "Blinding Lights",
                    Artist = "The Weeknd",
                    Album = "After Hours",
                    Genre = "Pop",
                    Mood = "Energetic",
                    Duration = "3:20",
                    ReleaseYear = 2019
                },

                new Song
                {
                    SongId = 2,
                    Title = "Cruel Summer",
                    Artist = "Taylor Swift",
                    Album = "Lover",
                    Genre = "Pop",
                    Mood = "Upbeat",
                    Duration = "2:58",
                    ReleaseYear = 2019
                },

                new Song
                {
                    SongId = 3,
                    Title = "Hotel California",
                    Artist = "Eagles",
                    Album = "Hotel California",
                    Genre = "Rock",
                    Mood = "Relaxed",
                    Duration = "6:30",
                    ReleaseYear = 1976
                },

                new Song
                {
                    SongId = 4,
                    Title = "Take Me Home, Country Roads",
                    Artist = "John Denver",
                    Album = "Poems, Prayers & Promises",
                    Genre = "Country",
                    Mood = "Relaxed",
                    Duration = "3:10",
                    ReleaseYear = 1971
                },

                new Song
                {
                    SongId = 5,
                    Title = "Lose Yourself",
                    Artist = "Eminem",
                    Album = "8 Mile Soundtrack",
                    Genre = "Hip-Hop",
                    Mood = "Motivational",
                    Duration = "5:26",
                    ReleaseYear = 2002
                }

            );
        }
    }
}
