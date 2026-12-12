using GymManagementSystem.ViewModels.Membership;
using GymManagementSystem.ViewModels.Session;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(UpdateSessionViewModel model, CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionForDeleteAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
