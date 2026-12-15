using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC2.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions.Include(S => S.Trainer).ToListAsync(ct);
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id,CancellationToken ct = default)
        {
            return await _dbContext.Sessions.Include(s => s.Trainer).FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}
