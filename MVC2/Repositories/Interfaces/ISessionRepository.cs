using MVC2.Entities;
using System.Linq.Expressions;

namespace MVC2.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);

    }
}
