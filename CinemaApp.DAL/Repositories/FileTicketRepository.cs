using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileTicketRepository : ITicketRepository
{
    private const char Separator = '|';
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private readonly string _filePath;

    public FileTicketRepository(string filePath)
    {
        _filePath = filePath;
        string? folder = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);
    }

    public List<Ticket> GetAll() => Load();

    public Ticket? GetById(int id) => Load().FirstOrDefault(t => t.Id == id);

    public void Add(Ticket ticket)
    {
        CheckSeparator(ticket);
        var tickets = Load();
        ticket.Id = tickets.Count == 0 ? 1 : tickets.Max(t => t.Id) + 1;
        tickets.Add(ticket);
        Save(tickets);
    }

    public void Update(Ticket ticket)
    {
        CheckSeparator(ticket);
        var tickets = Load();
        var existing = tickets.FirstOrDefault(t => t.Id == ticket.Id);
        if (existing == null) return;

        existing.SessionId = ticket.SessionId;
        existing.Row = ticket.Row;
        existing.Seat = ticket.Seat;
        existing.CustomerName = ticket.CustomerName;
        existing.Price = ticket.Price;
        existing.SoldAt = ticket.SoldAt;
        Save(tickets);
    }

    public void Delete(int id)
    {
        var tickets = Load();
        if (tickets.RemoveAll(t => t.Id == id) != 0)
            Save(tickets);
    }

    private List<Ticket> Load()
    {
        if (!File.Exists(_filePath)) return [];

        var tickets = new List<Ticket>();
        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(Separator);
            tickets.Add(new Ticket
            {
                Id = int.Parse(parts[0], CultureInfo.InvariantCulture),
                SessionId = int.Parse(parts[1], CultureInfo.InvariantCulture),
                Row = int.Parse(parts[2], CultureInfo.InvariantCulture),
                Seat = int.Parse(parts[3], CultureInfo.InvariantCulture),
                CustomerName = parts[4],
                Price = decimal.Parse(parts[5], CultureInfo.InvariantCulture),
                SoldAt = DateTime.ParseExact(parts[6], DateFormat, CultureInfo.InvariantCulture)
            });
        }
        return tickets;
    }

    private void Save(List<Ticket> tickets)
    {
        var lines = tickets.Select(t =>
            $"{t.Id}|{t.SessionId}|{t.Row}|{t.Seat}|{t.CustomerName}|{t.Price.ToString("0.00", CultureInfo.InvariantCulture)}|{t.SoldAt.ToString(DateFormat, CultureInfo.InvariantCulture)}");
        File.WriteAllLines(_filePath, lines);
    }

    private static void CheckSeparator(Ticket ticket)
    {
        if (ticket.CustomerName.Contains(Separator))
            throw new ArgumentException($"Müştərinin adında '{Separator}' simvolu ola bilməz");
    }
}