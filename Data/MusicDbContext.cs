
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
                },
                 new Song
                 {
                     SongId = 100,
                     Title = "Glimpse of Us",
                     Artist = "Joji",
                     Album = "SMITHEREENS",
                     Genre = "Pop",
                     Mood = "Sad",
                     Duration = "3:53",
                     ReleaseYear = 2022
                 },

                new Song
                {
                    SongId = 101,
                    Title = "Someone You Loved",
                    Artist = "Lewis Capaldi",
                    Album = "Divinely Uninspired to a Hellish Extent",
                    Genre = "Pop",
                    Mood = "Sad",
                    Duration = "3:02",
                    ReleaseYear = 2018
                },

                new Song
                {
                    SongId = 102,
                    Title = "drivers license",
                    Artist = "Olivia Rodrigo",
                    Album = "SOUR",
                    Genre = "Pop",
                    Mood = "Sad",
                    Duration = "4:02",
                    ReleaseYear = 2021
                },

                new Song
                {
                    SongId = 103,
                    Title = "When I Was Your Man",
                    Artist = "Bruno Mars",
                    Album = "Unorthodox Jukebox",
                    Genre = "Pop",
                    Mood = "Sad",
                    Duration = "3:33",
                    ReleaseYear = 2012
                },

                new Song
                {
                    SongId = 104,
                    Title = "Photograph",
                    Artist = "Ed Sheeran",
                    Album = "x",
                    Genre = "Pop",
                    Mood = "Relaxed",
                    Duration = "4:18",
                    ReleaseYear = 2014
                },

                new Song
                {
                    SongId = 105,
                    Title = "Levitating",
                    Artist = "Dua Lipa",
                    Album = "Future Nostalgia",
                    Genre = "Pop",
                    Mood = "Energetic",
                    Duration = "3:23",
                    ReleaseYear = 2020
                },

                new Song
                {
                    SongId = 106,
                    Title = "As It Was",
                    Artist = "Harry Styles",
                    Album = "Harry's House",
                    Genre = "Pop",
                    Mood = "Upbeat",
                    Duration = "2:47",
                    ReleaseYear = 2022
                },

                // Additional Rock Songs

                new Song
                {
                    SongId = 107,
                    Title = "Fix You",
                    Artist = "Coldplay",
                    Album = "X&Y",
                    Genre = "Rock",
                    Mood = "Sad",
                    Duration = "4:55",
                    ReleaseYear = 2005
                },

                new Song
                {
                    SongId = 108,
                    Title = "The Night We Met",
                    Artist = "Lord Huron",
                    Album = "Strange Trails",
                    Genre = "Rock",
                    Mood = "Sad",
                    Duration = "3:28",
                    ReleaseYear = 2015
                },

                new Song
                {
                    SongId = 109,
                    Title = "Mr. Brightside",
                    Artist = "The Killers",
                    Album = "Hot Fuss",
                    Genre = "Rock",
                    Mood = "Energetic",
                    Duration = "3:42",
                    ReleaseYear = 2003
                },

                new Song
                {
                    SongId = 110,
                    Title = "Dreams",
                    Artist = "Fleetwood Mac",
                    Album = "Rumours",
                    Genre = "Rock",
                    Mood = "Relaxed",
                    Duration = "4:17",
                    ReleaseYear = 1977
                },

                new Song
                {
                    SongId = 111,
                    Title = "Don't Stop Believin'",
                    Artist = "Journey",
                    Album = "Escape",
                    Genre = "Rock",
                    Mood = "Motivational",
                    Duration = "4:11",
                    ReleaseYear = 1981
                },

                // Additional Country Songs

                new Song
                {
                    SongId = 112,
                    Title = "Tennessee Whiskey",
                    Artist = "Chris Stapleton",
                    Album = "Traveller",
                    Genre = "Country",
                    Mood = "Relaxed",
                    Duration = "4:53",
                    ReleaseYear = 2015
                },

                new Song
                {
                    SongId = 113,
                    Title = "Need You Now",
                    Artist = "Lady A",
                    Album = "Need You Now",
                    Genre = "Country",
                    Mood = "Sad",
                    Duration = "4:37",
                    ReleaseYear = 2009
                },

                new Song
                {
                    SongId = 114,
                    Title = "Before He Cheats",
                    Artist = "Carrie Underwood",
                    Album = "Some Hearts",
                    Genre = "Country",
                    Mood = "Energetic",
                    Duration = "3:19",
                    ReleaseYear = 2005
                },

                new Song
                {
                    SongId = 115,
                    Title = "Wagon Wheel",
                    Artist = "Darius Rucker",
                    Album = "True Believers",
                    Genre = "Country",
                    Mood = "Upbeat",
                    Duration = "4:56",
                    ReleaseYear = 2013
                },

                // Additional Hip-Hop Songs

                new Song
                {
                    SongId = 116,
                    Title = "HUMBLE.",
                    Artist = "Kendrick Lamar",
                    Album = "DAMN.",
                    Genre = "Hip-Hop",
                    Mood = "Motivational",
                    Duration = "2:57",
                    ReleaseYear = 2017
                },

                new Song
                {
                    SongId = 117,
                    Title = "God's Plan",
                    Artist = "Drake",
                    Album = "Scorpion",
                    Genre = "Hip-Hop",
                    Mood = "Upbeat",
                    Duration = "3:18",
                    ReleaseYear = 2018
                },

                new Song
                {
                    SongId = 118,
                    Title = "Sicko Mode",
                    Artist = "Travis Scott",
                    Album = "Astroworld",
                    Genre = "Hip-Hop",
                    Mood = "Energetic",
                    Duration = "5:12",
                    ReleaseYear = 2018
                },

                new Song
                {
                    SongId = 119,
                    Title = "See You Again",
                    Artist = "Wiz Khalifa",
                    Album = "Furious 7 Soundtrack",
                    Genre = "Hip-Hop",
                    Mood = "Sad",
                    Duration = "3:49",
                    ReleaseYear = 2015
                }

            );
        }
    }
}
