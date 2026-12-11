using MVC2.ViewModels.MembershipViews;

namespace MVC2.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync (CancellationToken ct = default);
        Task<bool> CreateMembershipAsync (CreateMembershipViewModel createMembership,CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default);
    }
}
