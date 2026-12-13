namespace CinemaApp.BLL.Dtos;

public class SessionDto
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = "";
    public int Hall { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal Price { get; set; }
    public int SoldCount { get; set; }
}