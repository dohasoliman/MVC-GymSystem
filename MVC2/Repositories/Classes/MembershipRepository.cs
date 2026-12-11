using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC2.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership> ,IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlansAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null ?
                await _dbContext.Memberships.AsNoTracking().Include(M => M.Members).Include(M => M.Plans).ToListAsync(ct)
                : await _dbContext.Memberships.AsNoTracking().Include(M => M.Members).Include(M => M.Plans).Where(predicate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.Where(M => M.MembersId == memberId && M.EndDate > now).MaxAsync(M => (DateTime?)M.EndDate, ct);
        }
    }
}
