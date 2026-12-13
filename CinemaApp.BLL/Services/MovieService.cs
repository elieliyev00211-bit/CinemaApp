using CinemaApp.BLL.Dtos;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class MovieService
{
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;

    public MovieService(StorageType storage)
    {
        _movieRepo = RepositoryFactory.CreateMovieRepository(storage);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storage);
    }

    public List<MovieDto> GetAll() => _movieRepo.GetAll().Select(ToDto).ToList();

    public MovieDto GetById(int id) => ToDto(FindOrThrow(id));

    public void Add(MovieDto dto)
    {
        Validate(dto, ignoreId: null);
        var movie = ToEntity(dto);
        _movieRepo.Add(movie);
        dto.Id = movie.Id;
    }

    public void Update(MovieDto dto)
    {
        FindOrThrow(dto.Id);
        Validate(dto, ignoreId: dto.Id);
        _movieRepo.Update(ToEntity(dto));
    }

    public void Delete(int id)
    {
        FindOrThrow(id);

        // Q4: Seansı olan film silinə bilməz
        int sessionCount = _sessionRepo.GetAll().Count(s => s.MovieId == id);
        if (sessionCount > 0)
            throw new BusinessException($"Bu filmin {sessionCount} seansı var, əvvəlcə onları silin");

        _movieRepo.Delete(id);
    }

    // F3: Ada görə axtarış (böyük-kiçik hərf fərq etmir)
    public List<MovieDto> Search(string text)
    {
        return _movieRepo.GetAll()
            .Where(m => m.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    private Movie FindOrThrow(int id)
    {
        var movie = _movieRepo.GetById(id);
        if (movie == null)
            throw new BusinessException($"{id} nömrəli film tapılmadı");
        return movie;
    }

    private void Validate(MovieDto dto, int? ignoreId)
    {
        dto.Title = dto.Title.Trim();
        dto.Genre = dto.Genre.Trim();

        // Q1: Ad boş olmamalı və unikal olmalıdır (yeniləyəndə öz adı istisnadır)
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new BusinessException("Filmin adı boş ola bilməz");

        bool exists = _movieRepo.GetAll().Any(m =>
            m.Id != ignoreId &&
            m.Title.Equals(dto.Title, StringComparison.OrdinalIgnoreCase));
        if (exists)
            throw new BusinessException($"'{dto.Title}' adlı film artıq var");

        if (string.IsNullOrWhiteSpace(dto.Genre))
            throw new BusinessException("Janr boş ola bilməz");

        // Q2: Müddət 30–300 dəqiqə
        if (dto.DurationMinutes < 30 || dto.DurationMinutes > 300)
            throw new BusinessException("Müddət 30 ilə 300 dəqiqə arasında olmalıdır");

        // Q3: Yaş həddi yalnız 0, 6, 12, 16, 18
        int[] validAges = [0, 6, 12, 16, 18];
        if (!validAges.Contains(dto.AgeLimit))
            throw new BusinessException("Yaş həddi 0, 6, 12, 16 və ya 18 olmalıdır");
    }

    private static MovieDto ToDto(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Genre = m.Genre,
        DurationMinutes = m.DurationMinutes,
        AgeLimit = m.AgeLimit
    };

    private static Movie ToEntity(MovieDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Genre = dto.Genre,
        DurationMinutes = dto.DurationMinutes,
        AgeLimit = dto.AgeLimit
    };
}