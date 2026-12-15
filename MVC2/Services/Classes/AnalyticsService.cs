using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.Analytics;

namespace MVC2.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public AnalyticsService(
            IMemberRepository memberRepository,
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository,
            ISessionRepository sessionRepository,
            ITrainerRepository trainerRepository
            )
        {
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(P => P.IsActive == true, ct);
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepository.CountAsync(null, ct),
                ActiveMembers = await _memberRepository.CountAsync(M => M.Plans.Any(S => S.StartDate > DateTime.Now && S.EndDate > DateTime.Now), ct),
                TotalTrainers = await _trainerRepository.CountAsync(null, ct),
                ActivePlans = plans.Count(),
                UpcomingSessions = await _sessionRepository.CountAsync(S => S.StartDate > DateTime.Now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(S => S.EndDate <= DateTime.Now, ct),

            };
        }
    }
}
