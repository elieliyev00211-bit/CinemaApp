using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public interface ISessionRepository
{
    List<Session> GetAll();
    Session? GetById(int id);
    void Add(Session session);
    void Update(Session session);
    void Delete(int id);
}