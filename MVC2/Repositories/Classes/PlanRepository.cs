using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC2.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate, CancellationToken ct = default)
        {
            return predicate is null ?
                await _dbContext.Plans.AsNoTracking().ToListAsync() :
                await _dbContext.Plans.AsNoTracking().Where(predicate).ToListAsync();
        }
    }
}
