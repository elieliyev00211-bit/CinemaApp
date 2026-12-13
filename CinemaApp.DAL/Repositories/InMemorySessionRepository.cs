using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemorySessionRepository : ISessionRepository
{
    private static readonly List<Session> _sessions =
    [
        new Session { Id = 1, MovieId = 1, Hall = 1, StartTime = DateTime.Today.AddHours(19), Price = 10.00m },
        new Session { Id = 2, MovieId = 3, Hall = 2, StartTime = DateTime.Today.AddHours(18).AddMinutes(30), Price = 9.00m },
        new Session { Id = 3, MovieId = 4, Hall = 3, StartTime = DateTime.Today.AddHours(21), Price = 5.00m },
        new Session { Id = 4, MovieId = 2, Hall = 1, StartTime = DateTime.Today.AddHours(21).AddMinutes(30), Price = 8.00m }
    ];

    public List<Session> GetAll() => _sessions;

    public Session? GetById(int id) => _sessions.FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        session.Id = _sessions.Count == 0 ? 1 : _sessions.Max(s => s.Id) + 1;
        _sessions.Add(session);
    }

    public void Update(Session session)
    {
        var existing = GetById(session.Id);
        if (existing == null) return;

        existing.MovieId = session.MovieId;
        existing.Hall = session.Hall;
        existing.StartTime = session.StartTime;
        existing.Price = session.Price;
    }

    public void Delete(int id) => _sessions.RemoveAll(s => s.Id == id);
}