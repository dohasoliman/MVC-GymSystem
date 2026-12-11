using MVC2.Entities;
using System.Linq.Expressions;

namespace MVC2.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>? predicate,CancellationToken ct = default);
    }
}
