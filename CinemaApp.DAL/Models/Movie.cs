namespace CinemaApp.DAL.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int AgeLimit { get; set; } // 0, 6, 12, 16, 18
}