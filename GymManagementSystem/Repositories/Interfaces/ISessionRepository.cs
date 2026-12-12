using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session,bool>>? predicate = null, CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerAsync(int id, bool tracking = false, CancellationToken ct = default);
        Task<DateTime?> GetConflictSessionEndDateAsync(int trainerId, DateTime startDate, DateTime endDate, int? excludeSessionId = null, CancellationToken ct = default);
    }
}
