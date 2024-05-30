namespace VideoGameLibrary.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AgeRating { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Genre { get; set; }
    }

}
