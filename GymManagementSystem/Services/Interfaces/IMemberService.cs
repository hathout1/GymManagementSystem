using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Plan;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
