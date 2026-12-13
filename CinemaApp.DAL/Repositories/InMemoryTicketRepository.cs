using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemoryTicketRepository : ITicketRepository
{
    private static readonly List<Ticket> _tickets =
    [
        new Ticket { Id = 1, SessionId = 2, Row = 1, Seat = 3, CustomerName = "Elvin", Price = 9.00m, SoldAt = DateTime.Now.AddHours(-2) },
        new Ticket { Id = 2, SessionId = 2, Row = 1, Seat = 4, CustomerName = "Ləman", Price = 9.00m, SoldAt = DateTime.Now.AddHours(-2) },
        new Ticket { Id = 3, SessionId = 1, Row = 3, Seat = 6, CustomerName = "Kamran", Price = 10.00m, SoldAt = DateTime.Now.AddHours(-1) }
    ];

    public List<Ticket> GetAll() => _tickets;

    public Ticket? GetById(int id) => _tickets.FirstOrDefault(t => t.Id == id);

    public void Add(Ticket ticket)
    {
        ticket.Id = _tickets.Count == 0 ? 1 : _tickets.Max(t => t.Id) + 1;
        _tickets.Add(ticket);
    }

    public void Update(Ticket ticket)
    {
        var existing = GetById(ticket.Id);
        if (existing == null) return;

        existing.SessionId = ticket.SessionId;
        existing.Row = ticket.Row;
        existing.Seat = ticket.Seat;
        existing.CustomerName = ticket.CustomerName;
        existing.Price = ticket.Price;
        existing.SoldAt = ticket.SoldAt;
    }

    public void Delete(int id) => _tickets.RemoveAll(t => t.Id == id);
}