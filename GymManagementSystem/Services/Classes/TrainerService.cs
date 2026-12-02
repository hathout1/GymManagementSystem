using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;
        private readonly ISessionRepository _sessionRepo;

        public TrainerService(ITrainerRepository trainerRepo, IMapper mapper, ISessionRepository sessionRepo)
        {
            _trainerRepo = trainerRepo;
            _mapper = mapper;
            _sessionRepo = sessionRepo;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough =  model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-20);
            if (!isOldEnough)
                return false;

            var isPhoneExists = await _trainerRepo.AnyAsync(T => T.Phone == model.Phone, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _trainerRepo.AnyAsync(T => T.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            var result = await _trainerRepo.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, true, ct);
            if (trainer is null)
                return false;

            var hasFutureSessions = await _sessionRepo.AnyAsync(S => S.TrainerId == id && S.StartDate > DateTime.Now, ct);
            if (hasFutureSessions)
                return false;

            return await _trainerRepo.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTrainerWithSessionsAsync(id, ct);
            if (trainer is null)
                return null;

            return _mapper.Map<Trainer, TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, false, ct);

            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, true, ct);
            if (trainer is null)
                return false;

            var isPhoneExists = await _trainerRepo.AnyAsync(T => T.Phone == model.Phone && T.Id != id, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _trainerRepo.AnyAsync(T => T.Email == model.Email && T.Id != id, ct);
            if (isEmailExists)
                return false;

            _mapper.Map<UpdateTrainerViewModel, Trainer>(model, trainer);

            var result = await _trainerRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
