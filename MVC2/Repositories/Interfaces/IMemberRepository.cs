using MVC2.Entities;
using System.Linq.Expressions;

namespace MVC2.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurrentMembership(int memberId, DateTime now, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
