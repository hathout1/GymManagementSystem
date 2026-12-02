using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Membership;

namespace GymManagementSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepo, IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
