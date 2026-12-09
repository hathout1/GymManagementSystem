using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository :GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking()
                                              .Include(MS => MS.Member)
                                              .Include(MS => MS.Plan);

            if(predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(MS => MS.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                                         .Where(M => M.MemberId == memberId && M.EndDate > dateTime)
                                         .Select(M => M.EndDate)
                                         .MaxAsync(endDate => (DateTime?)endDate, ct);
        }
    }
}
