using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions.AsNoTracking()
                                           .Include(S => S.Trainer);

            if(predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(S => S.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetConflictSessionEndDateAsync(int trainerId, DateTime startDate, DateTime endDate, int? excludeSessionId = null, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                                         .Where(S => S.TrainerId == trainerId && S.EndDate > startDate && S.StartDate < endDate)
                                         .Select(S => S.EndDate)
                                         .MaxAsync(endDate => (DateTime?)endDate, ct);
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int id, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions.Include(S => S.Trainer);

            if (!tracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(S => S.Id == id, ct);
        }
    }
}
