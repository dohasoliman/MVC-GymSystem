using AutoMapper;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.SessionViews;
using System.Runtime.Intrinsics.X86;

namespace MVC2.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, IMapper mapper, ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default)
        {
            var sessions =  await _sessionRepository.GetAllWithTrainerAsync(ct);
            var sessionViewModel = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            return sessionViewModel;
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetails(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id, ct);
            if(session is null) return null;

            var sessionDetails = _mapper.Map<SessionDetailsViewModel>(session);
            return sessionDetails;
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default)
        {
           var trainers =  await _trainerRepository.GetAllAsync(ct);
            var trainerViewModel = _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
            return trainerViewModel;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (createSession.EndDate <= createSession.StartDate || createSession.StartDate <= DateTime.Now) return false;
            var sessionView = _mapper.Map<Session>(createSession);
            return await _sessionRepository.AddAsync(sessionView, ct) > 0;
        }
        public async Task<bool> UpdateSessionAsync(int id,EditSessionViewModel editSession, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id, ct);
            if (session is null || editSession.EndDate <= editSession.StartDate || editSession.StartDate <= DateTime.Now) return false;
            session.Description = editSession.Description;
            session.TrainerId = editSession.TrainerId;
            session.StartDate = editSession.StartDate;
            session.EndDate = editSession.EndDate;

            return await _sessionRepository.UpdateAsync(ct) > 0;
            
        }

        public async Task<EditSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var sessionEdit = await _sessionRepository.GetByIdAsync(id, ct);
            if(sessionEdit is null || sessionEdit.StartDate <= DateTime.Now) return null;
            return _mapper.Map<EditSessionViewModel>(sessionEdit);
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return false;
           return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }
    }
}
