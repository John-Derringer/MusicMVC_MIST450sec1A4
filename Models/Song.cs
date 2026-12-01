using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace MusicMVC_MIST450sec1A4.Models
{
    public class Song
    {
        [Key]
        public int SongId { get; set; }

        [DisplayName("Song Title")]
        public string Title { get; set; }


        public string Artist { get; set; }

        public string Album{ get; set; }

        public string Genre { get; set; }

        public string Mood { get; set; }

        [DisplayName("Duration")]
        public string Duration { get; set; }
       
        
        [DisplayName(" Release Year")]
        public int ReleaseYear { get; set; }
    }
}
