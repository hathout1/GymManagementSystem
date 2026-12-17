using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(M => M.Memberships
                                                          .Where(MS => MS.EndDate > DateTime.Now)
                                                          .OrderBy(MS => MS.StartDate)
                                                          .Take(1))
                                           .ThenInclude(MS => MS.Plan)
                                           .FirstOrDefaultAsync(M => M.Id == id, ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Where(M => M.Id == memberId)
                                           .Select(M => M.PhotoUrl)
                                           .FirstOrDefaultAsync(ct);
        }
    }
}
