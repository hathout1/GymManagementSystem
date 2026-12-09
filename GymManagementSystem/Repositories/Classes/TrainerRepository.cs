using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Trainer?> GetTrainerWithSessionsAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking()
                                            .Include(T => T.Sessions)
                                            .FirstOrDefaultAsync(T => T.Id == id, ct);
        }
    }
}
