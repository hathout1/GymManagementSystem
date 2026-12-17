using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepo;
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Session> _sessionRepo;
        private readonly IPlanRepository _planRepo;

        public AnalyticsService(IGenericRepository<Member> memberRepo,
                                IGenericRepository<Trainer> trainerRepo,
                                IGenericRepository<Session> sessionRepo,
                                IPlanRepository planRepo)
        {
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
            _planRepo = planRepo;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct),
                ActiveMembers = await _memberRepo.CountAsync(M => M.Memberships.Any(MS => MS.StartDate < DateTime.Now && MS.EndDate > DateTime.Now), ct),
                TotalTrainers = await _trainerRepo.CountAsync(ct: ct),
                ActivePlans = (await _planRepo.GetAllAsync(P => P.IsActive)).Count(),
                UpcomingSessions = await _sessionRepo.CountAsync(S => S.StartDate > DateTime.Now, ct),
                OngoingSessions = await _sessionRepo.CountAsync(S => S.StartDate < DateTime.Now && S.EndDate > DateTime.Now, ct),
                CompletedSessions = await _sessionRepo.CountAsync(S => S.StartDate < DateTime.Now, ct),
            };
        }
    }
}
