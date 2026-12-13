using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileMovieRepository : IMovieRepository
{
    private const char Separator = '|';
    private readonly string _filePath;

    public FileMovieRepository(string filePath)
    {
        _filePath = filePath;
        string? folder = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);
    }

    public List<Movie> GetAll() => Load();

    public Movie? GetById(int id) => Load().FirstOrDefault(m => m.Id == id);

    public void Add(Movie movie)
    {
        CheckSeparator(movie);
        var movies = Load();
        movie.Id = movies.Count == 0 ? 1 : movies.Max(m => m.Id) + 1;
        movies.Add(movie);
        Save(movies);
    }

    public void Update(Movie movie)
    {
        CheckSeparator(movie);
        var movies = Load();
        var existing = movies.FirstOrDefault(m => m.Id == movie.Id);
        if (existing == null) return;

        existing.Title = movie.Title;
        existing.Genre = movie.Genre;
        existing.DurationMinutes = movie.DurationMinutes;
        existing.AgeLimit = movie.AgeLimit;
        Save(movies);
    }

    public void Delete(int id)
    {
        var movies = Load();
        if (movies.RemoveAll(m => m.Id == id) != 0)
            Save(movies);
    }

    private List<Movie> Load()
    {
        if (!File.Exists(_filePath)) return [];

        var movies = new List<Movie>();
        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(Separator);
            movies.Add(new Movie
            {
                Id = int.Parse(parts[0], CultureInfo.InvariantCulture),
                Title = parts[1],
                Genre = parts[2],
                DurationMinutes = int.Parse(parts[3], CultureInfo.InvariantCulture),
                AgeLimit = int.Parse(parts[4], CultureInfo.InvariantCulture)
            });
        }
        return movies;
    }

    private void Save(List<Movie> movies)
    {
        var lines = movies.Select(m =>
            $"{m.Id}|{m.Title}|{m.Genre}|{m.DurationMinutes}|{m.AgeLimit}");
        File.WriteAllLines(_filePath, lines);
    }

    private static void CheckSeparator(Movie movie)
    {
        if (movie.Title.Contains(Separator) || movie.Genre.Contains(Separator))
            throw new ArgumentException($"Mətn sahələrində '{Separator}' simvolu ola bilməz");
    }
}