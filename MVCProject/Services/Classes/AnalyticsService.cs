using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels;

namespace MVCProject.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IPlanRepositoty _planRepository;

        public AnalyticsService(IGenericRepository<Member> memberRepository, IGenericRepository<Trainer> trainerRepository, IGenericRepository<Session> sessionRepository, IPlanRepositoty planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }

        public IGenericRepository<Trainer> TrainerRepository { get; }

        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var plans = await _planRepository.GetAllAsync(ct);
            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.MemberSubscriptions.Any(s => s.StartDate <= now && s.EndDate >= now), ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                ActivePlans = plans.Count(p => p.IsActive),
                UpcomingSessions = await _sessionRepository.CountAsync(s => s.StartDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(s => s.EndDate < now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate >= now, ct)
            };
        }
    }
}
