using AutoMapper;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.MembershipViews;

namespace MVC2.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper, IMemberRepository memberRepository, IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.FirstOrDefaultAsync(M => M.Id == id && M.EndDate > DateTime.Now,true ,ct);
            if (membership is null) return false;

            if(membership.StartDate > DateTime.Now)
            {
                return await _membershipRepository.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepository.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if(!await _memberRepository.AnyAsync(M => M.Id == createMembership.MemberId, ct)) return false;
            var plan =await _planRepository.GetByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if(startDate < DateTime.Now.Date) return false;

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var membership = new Membership()
            {
                MembersId = createMembership.MemberId,
                PlansId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipWithMemberAndPlansAsync(ct: ct);

            var membershipViewModels=  _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return membershipViewModels;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
           

        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(P => P.IsActive == true, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
           
        }
    }
}
