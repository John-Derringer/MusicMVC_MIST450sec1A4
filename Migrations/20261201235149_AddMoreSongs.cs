using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MusicMVC_MIST450sec1A4.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreSongs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Playlists");

            migrationBuilder.InsertData(
                table: "Songs",
                columns: new[] { "SongId", "Album", "Artist", "Duration", "Genre", "Mood", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 100, "SMITHEREENS", "Joji", "3:53", "Pop", "Sad", 2022, "Glimpse of Us" },
                    { 101, "Divinely Uninspired to a Hellish Extent", "Lewis Capaldi", "3:02", "Pop", "Sad", 2018, "Someone You Loved" },
                    { 102, "SOUR", "Olivia Rodrigo", "4:02", "Pop", "Sad", 2021, "drivers license" },
                    { 103, "Unorthodox Jukebox", "Bruno Mars", "3:33", "Pop", "Sad", 2012, "When I Was Your Man" },
                    { 104, "x", "Ed Sheeran", "4:18", "Pop", "Relaxed", 2014, "Photograph" },
                    { 105, "Future Nostalgia", "Dua Lipa", "3:23", "Pop", "Energetic", 2020, "Levitating" },
                    { 106, "Harry's House", "Harry Styles", "2:47", "Pop", "Upbeat", 2022, "As It Was" },
                    { 107, "X&Y", "Coldplay", "4:55", "Rock", "Sad", 2005, "Fix You" },
                    { 108, "Strange Trails", "Lord Huron", "3:28", "Rock", "Sad", 2015, "The Night We Met" },
                    { 109, "Hot Fuss", "The Killers", "3:42", "Rock", "Energetic", 2003, "Mr. Brightside" },
                    { 110, "Rumours", "Fleetwood Mac", "4:17", "Rock", "Relaxed", 1977, "Dreams" },
                    { 111, "Escape", "Journey", "4:11", "Rock", "Motivational", 1981, "Don't Stop Believin'" },
                    { 112, "Traveller", "Chris Stapleton", "4:53", "Country", "Relaxed", 2015, "Tennessee Whiskey" },
                    { 113, "Need You Now", "Lady A", "4:37", "Country", "Sad", 2009, "Need You Now" },
                    { 114, "Some Hearts", "Carrie Underwood", "3:19", "Country", "Energetic", 2005, "Before He Cheats" },
                    { 115, "True Believers", "Darius Rucker", "4:56", "Country", "Upbeat", 2013, "Wagon Wheel" },
                    { 116, "DAMN.", "Kendrick Lamar", "2:57", "Hip-Hop", "Motivational", 2017, "HUMBLE." },
                    { 117, "Scorpion", "Drake", "3:18", "Hip-Hop", "Upbeat", 2018, "God's Plan" },
                    { 118, "Astroworld", "Travis Scott", "5:12", "Hip-Hop", "Energetic", 2018, "Sicko Mode" },
                    { 119, "Furious 7 Soundtrack", "Wiz Khalifa", "3:49", "Hip-Hop", "Sad", 2015, "See You Again" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "SongId",
                keyValue: 119);

            migrationBuilder.CreateTable(
                name: "Playlists",
                columns: table => new
                {
                    PlaylistId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Playlists", x => x.PlaylistId);
                });
        }
    }
}
