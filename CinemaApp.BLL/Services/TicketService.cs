using CinemaApp.BLL.Dtos;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private readonly ITicketRepository _ticketRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;

    public TicketService(StorageType storage)
    {
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storage);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storage);
        _movieRepo = RepositoryFactory.CreateMovieRepository(storage);
    }

    // F7: Oturacaq xəritəsi üçün satılmış yerlərin siyahısı (UI özü [X] çəkəcək)
    public List<(int Row, int Seat)> GetSoldSeats(int sessionId)
    {
        FindSessionOrThrow(sessionId);
        return _ticketRepo.GetAll()
            .Where(t => t.SessionId == sessionId)
            .Select(t => (t.Row, t.Seat))
            .ToList();
    }

    // F10: Seansın bütün biletləri
    public List<TicketDto> GetTicketsBySession(int sessionId)
    {
        FindSessionOrThrow(sessionId);
        return _ticketRepo.GetAll()
            .Where(t => t.SessionId == sessionId)
            .Select(ToDto)
            .ToList();
    }

    public TicketDto GetById(int id)
    {
        var ticket = _ticketRepo.GetById(id);
        if (ticket == null)
            throw new BusinessException($"{id} nömrəli bilet tapılmadı");
        return ToDto(ticket);
    }

    // F8: Bilet satışı (Q11–Q15)
    public TicketDto Sell(TicketDto dto)
    {
        var session = FindSessionOrThrow(dto.SessionId);
        var movie = _movieRepo.GetById(session.MovieId)
            ?? throw new BusinessException("Seansın filmi tapılmadı");

        // Q11: Bilet yalnız başlamamış seansa satılır
        if (session.StartTime <= DateTime.Now)
            throw new BusinessException("Seans artıq başlayıb");

        // Q12: Sıra 1–5, yer 1–8
        if (dto.Row < 1 || dto.Row > 5 || dto.Seat < 1 || dto.Seat > 8)
            throw new BusinessException("Sıra 1–5, yer 1–8 arasında olmalıdır");

        // Q13: Satılmış yer ikinci dəfə satılmır
        bool isTaken = _ticketRepo.GetAll().Any(t =>
            t.SessionId == dto.SessionId && t.Row == dto.Row && t.Seat == dto.Seat);
        if (isTaken)
            throw new BusinessException($"Sıra {dto.Row}, yer {dto.Seat} artıq satılıb");

        // Q14: Müştərinin yaşı filmin yaş həddindən az ola bilməz
        if (dto.CustomerAge < movie.AgeLimit)
            throw new BusinessException($"Bu film {movie.AgeLimit}+ yaş üçündür");

        // Q15: Müştərinin adı boş olmamalıdır
        dto.CustomerName = dto.CustomerName.Trim();
        if (string.IsNullOrWhiteSpace(dto.CustomerName))
            throw new BusinessException("Müştərinin adı boş ola bilməz");

        var ticket = new Ticket
        {
            SessionId = session.Id,
            Row = dto.Row,
            Seat = dto.Seat,
            CustomerName = dto.CustomerName,
            Price = session.Price, // Satış anındakı qiymət sabit qalır
            SoldAt = DateTime.Now
        };

        _ticketRepo.Add(ticket);
        return ToDto(ticket);
    }

    // F9: Bileti qaytar (Q16)
    public void Refund(int ticketId)
    {
        var ticket = _ticketRepo.GetById(ticketId);
        if (ticket == null)
            throw new BusinessException($"{ticketId} nömrəli bilet tapılmadı");

        var session = FindSessionOrThrow(ticket.SessionId);

        // Q16: Seansa ən azı 60 dəqiqə qalanda qaytarıla bilər
        if ((session.StartTime - DateTime.Now).TotalMinutes < 60)
            throw new BusinessException("Seansa 60 dəqiqədən az qalıb, bilet qaytarıla bilməz");

        _ticketRepo.Delete(ticketId);
    }

    // F11: Film üzrə gəlir hesabatı
    public List<(string MovieTitle, int TicketCount, decimal Revenue)> GetMovieRevenueReport()
    {
        var movies = _movieRepo.GetAll();
        var sessions = _sessionRepo.GetAll();
        var tickets = _ticketRepo.GetAll();

        return movies.Select(m =>
        {
            var movieSessionIds = sessions.Where(s => s.MovieId == m.Id).Select(s => s.Id).ToHashSet();
            var movieTickets = tickets.Where(t => movieSessionIds.Contains(t.SessionId)).ToList();
            return (MovieTitle: m.Title, TicketCount: movieTickets.Count, Revenue: movieTickets.Sum(t => t.Price));
        })
        .OrderByDescending(x => x.Revenue)
        .ToList();
    }

    private Session FindSessionOrThrow(int sessionId)
    {
        var session = _sessionRepo.GetById(sessionId);
        if (session == null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");
        return session;
    }

    private TicketDto ToDto(Ticket t)
    {
        var session = _sessionRepo.GetById(t.SessionId);
        var movie = session != null ? _movieRepo.GetById(session.MovieId) : null;
        return new TicketDto
        {
            Id = t.Id,
            SessionId = t.SessionId,
            MovieTitle = movie?.Title ?? "Naməlum",
            Hall = session?.Hall ?? 0,
            SessionStartTime = session?.StartTime ?? DateTime.MinValue,
            Row = t.Row,
            Seat = t.Seat,
            CustomerName = t.CustomerName,
            Price = t.Price,
            SoldAt = t.SoldAt
        };
    }
}