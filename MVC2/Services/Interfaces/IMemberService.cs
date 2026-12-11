using MVC2.ViewModels.MemberViews;

namespace MVC2.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemebersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember,CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);

    }
}
