using MVC2.ViewModels.SessionViews;

namespace MVC2.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GetSessionDetails(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default);
        Task<EditSessionViewModel?> GetSessionToUpdateAsync (int id, CancellationToken ct = default);
        Task<bool> CreateSessionAsync (CreateSessionViewModel createSession, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id,EditSessionViewModel editSession, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);

    }
}
