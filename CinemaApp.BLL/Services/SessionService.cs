using CinemaApp.BLL.Dtos;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private const int CleaningMinutes = 15;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;
    private readonly ITicketRepository _ticketRepo;

    public SessionService(StorageType storage)
    {
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storage);
        _movieRepo = RepositoryFactory.CreateMovieRepository(storage);
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storage);
    }

    // F4: Vaxta görə sıralanmış seanslar siyahısı
    public List<SessionDto> GetAll()
    {
        return _sessionRepo.GetAll()
            .OrderBy(s => s.StartTime)
            .Select(ToDto)
            .ToList();
    }

    // F6: Bugünkü seanslar
    public List<SessionDto> GetTodaySessions()
    {
        return _sessionRepo.GetAll()
            .Where(s => s.StartTime.Date == DateTime.Today)
            .OrderBy(s => s.StartTime)
            .Select(ToDto)
            .ToList();
    }

    public SessionDto GetById(int id) => ToDto(FindOrThrow(id));

    public void Add(SessionDto dto)
    {
        Validate(dto, ignoreId: null);
        var session = ToEntity(dto);
        _sessionRepo.Add(session);
        dto.Id = session.Id;
    }

    public void Update(SessionDto dto)
    {
        var existing = FindOrThrow(dto.Id);

        // Q10: Bileti satılmış seansın filmi və ya zalı dəyişdirilə bilməz
        int soldCount = _ticketRepo.GetAll().Count(t => t.SessionId == dto.Id);
        if (soldCount > 0 && (existing.MovieId != dto.MovieId || existing.Hall != dto.Hall))
            throw new BusinessException($"Bu seansa {soldCount} bilet satılıb, filmi və ya zalı dəyişdirilə bilməz");

        Validate(dto, ignoreId: dto.Id);
        _sessionRepo.Update(ToEntity(dto));
    }

    public void Delete(int id)
    {
        FindOrThrow(id);

        // Q10: Bileti satılmış seans silinə bilməz
        int soldCount = _ticketRepo.GetAll().Count(t => t.SessionId == id);
        if (soldCount > 0)
            throw new BusinessException($"Bu seansa {soldCount} bilet satılıb");

        _sessionRepo.Delete(id);
    }

    private Session FindOrThrow(int id)
    {
        var session = _sessionRepo.GetById(id);
        if (session == null)
            throw new BusinessException($"{id} nömrəli seans tapılmadı");
        return session;
    }

    private void Validate(SessionDto dto, int? ignoreId)
    {
        // Q5: Seansın filmi mövcud olmalıdır
        var movie = _movieRepo.GetById(dto.MovieId);
        if (movie == null)
            throw new BusinessException($"{dto.MovieId} nömrəli film tapılmadı");

        // Q6: Zal yalnız 1, 2 və ya 3
        if (dto.Hall < 1 || dto.Hall > 3)
            throw new BusinessException("Belə zal yoxdur (yalnız 1, 2 və ya 3)");

        // Q7: Qiymət 0-dan böyük
        if (dto.Price <= 0)
            throw new BusinessException("Qiymət 0-dan böyük olmalıdır");

        // Q8: Seans keçmiş vaxta qoyula bilməz
        if (dto.StartTime < DateTime.Now)
            throw new BusinessException("Seans keçmiş vaxtda ola bilməz");

        // Q9: Eyni zalda seanslar toqquşmamalıdır (+ 15 dəq təmizlik)
        DateTime newStart = dto.StartTime;
        DateTime newEnd = newStart.AddMinutes(movie.DurationMinutes + CleaningMinutes);

        foreach (var other in _sessionRepo.GetAll().Where(s => s.Hall == dto.Hall && s.Id != ignoreId))
        {
            var otherMovie = _movieRepo.GetById(other.MovieId);
            int otherDuration = otherMovie?.DurationMinutes ?? 0;
            DateTime otherStart = other.StartTime;
            DateTime otherEnd = otherStart.AddMinutes(otherDuration + CleaningMinutes);

            if (newStart < otherEnd && otherStart < newEnd)
            {
                string title = otherMovie?.Title ?? "Naməlum";
                throw new BusinessException(
                    $"Zal {dto.Hall} bu vaxtda məşğuldur: {otherStart:HH:mm}–{otherEnd:HH:mm} '{title}'");
            }
        }
    }

    private SessionDto ToDto(Session s)
    {
        var movie = _movieRepo.GetById(s.MovieId);
        int duration = movie?.DurationMinutes ?? 0;
        return new SessionDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            MovieTitle = movie?.Title ?? "Naməlum",
            Hall = s.Hall,
            StartTime = s.StartTime,
            EndTime = s.StartTime.AddMinutes(duration + CleaningMinutes),
            Price = s.Price,
            SoldCount = _ticketRepo.GetAll().Count(t => t.SessionId == s.Id)
        };
    }

    private static Session ToEntity(SessionDto dto) => new()
    {
        Id = dto.Id,
        MovieId = dto.MovieId,
        Hall = dto.Hall,
        StartTime = dto.StartTime,
        Price = dto.Price
    };
}