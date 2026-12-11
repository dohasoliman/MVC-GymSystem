using MVC2.Entities;
using System.Linq.Expressions;

namespace MVC2.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {

        Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlansAsync(Expression<Func<Membership, bool>>? predicate = null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync (int memberId,DateTime now,CancellationToken ct = default);
    }
}
