using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Session;

namespace GymManagementSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;
        private readonly IMapper _mapper;
        private readonly ITrainerRepository _trainerRepo;

        public SessionService(ISessionRepository sessionRepo, IMapper mapper, ITrainerRepository trainerRepo)
        {
            _sessionRepo = sessionRepo;
            _mapper = mapper;
            _trainerRepo = trainerRepo;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var isTrainerExists = await _trainerRepo.AnyAsync(T => T.Id == model.TrainerId, ct);
            if (!isTrainerExists)
                return false;

            if (!model.StartDate.HasValue || !model.EndDate.HasValue)
                return false;

            if (model.StartDate < DateTime.Now || model.EndDate <= model.StartDate)
                return false;

            var conflictSessions = await _sessionRepo.GetConflictSessionEndDateAsync(model.TrainerId, model.StartDate.Value, model.EndDate.Value, ct: ct);
            if (conflictSessions.HasValue)
                return false;

            var session = new Session()
            {
                TrainerId = model.TrainerId,
                Description = model.Description,
                Capacity = model.Capacity,
                StartDate = model.StartDate.Value,
                EndDate = model.EndDate.Value,
                CreatedAt = DateTime.Now,
            };

            return await _sessionRepo.AddAsync(session, ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, true, ct);

            if (session is null)
                return false;

            var model = _mapper.Map<SessionViewModel>(session);

            if(model.Status == "Ongoing")
                return false;

            return await _sessionRepo.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllSessionsWithTrainerAsync(ct: ct);

            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, false, ct);

            if (session is null)
                return null;

            return _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<SessionViewModel?> GetSessionForDeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, false, ct);
            if (session is null)
                return null;

            var model = _mapper.Map<SessionViewModel>(session);

            if (model.Status == "Ongoing")
                return null;

            return model;
        }

        public async Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(id, false, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);

        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
        }

        public async Task<bool> UpdateSessionAsync(UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(model.Id, true, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return false;

            if(!model.StartDate.HasValue || !model.EndDate.HasValue)
                return false;

            var startDate = model.StartDate.Value;
            var endDate = model.EndDate.Value;
            if(startDate < DateTime.Now || endDate <= startDate)
                return false;

            var isTrainerExists = await _trainerRepo.AnyAsync(T => T.Id == model.TrainerId, ct);
            if(!isTrainerExists)
                return false;

            var conflictSessions = await _sessionRepo.GetConflictSessionEndDateAsync(model.TrainerId, startDate, endDate, model.Id, ct);
            if (conflictSessions.HasValue)
                return false;

            session.Description = model.Description;
            session.StartDate = startDate;
            session.EndDate = endDate;
            session.TrainerId = model.TrainerId;

            return await _sessionRepo.UpdateAsync(ct) > 0;
        }
    }
}
