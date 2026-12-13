using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL;

public static class RepositoryFactory
{
    private static readonly string BaseFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "CinemaApp");

    public static IMovieRepository CreateMovieRepository(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemoryMovieRepository(),
        StorageType.File => new FileMovieRepository(Path.Combine(BaseFolder, "movies.txt")),
        _ => throw new BusinessException($"Naməlum saxlama növü: {storage}")
    };

    public static ISessionRepository CreateSessionRepository(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemorySessionRepository(),
        StorageType.File => new FileSessionRepository(Path.Combine(BaseFolder, "sessions.txt")),
        _ => throw new BusinessException($"Naməlum saxlama növü: {storage}")
    };

    public static ITicketRepository CreateTicketRepository(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemoryTicketRepository(),
        StorageType.File => new FileTicketRepository(Path.Combine(BaseFolder, "tickets.txt")),
        _ => throw new BusinessException($"Naməlum saxlama növü: {storage}")
    };
}