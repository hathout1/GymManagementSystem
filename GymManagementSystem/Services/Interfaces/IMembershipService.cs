using GymManagementSystem.ViewModels.Membership;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
