namespace CinemaApp.DAL.Models;

public class Session
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int Hall { get; set; } // 1, 2 və ya 3
    public DateTime StartTime { get; set; }
    public decimal Price { get; set; }
}