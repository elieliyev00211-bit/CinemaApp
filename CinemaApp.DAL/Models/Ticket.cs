namespace CinemaApp.DAL.Models;

public class Ticket
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int Row { get; set; } // 1–5
    public int Seat { get; set; } // 1–8
    public string CustomerName { get; set; } = "";
    public decimal Price { get; set; } // Satış anındakı qiymət
    public DateTime SoldAt { get; set; }
}