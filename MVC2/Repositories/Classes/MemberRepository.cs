using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC2.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member> ,IMemberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithCurrentMembership(int memberId, DateTime now, CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking().Include(M => M.Plans.Where(MP => MP.EndDate > now).OrderBy(MP => MP.StartDate).Take(1))
                .ThenInclude(MP => MP.Plans).FirstOrDefaultAsync(M => M.Id == memberId, ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Where(M => M.Id == memberId).Select(M => M.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
