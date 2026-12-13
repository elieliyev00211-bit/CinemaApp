namespace CinemaApp.BLL.Dtos;

public class MovieDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int AgeLimit { get; set; }
}