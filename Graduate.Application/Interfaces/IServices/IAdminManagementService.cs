using Graduate.Application.Contracts.Techinican;

namespace Graduate.Application.Interfaces.IServices
{
    public interface IAdminManagementService
    {
        Task PromoteUserToAdminAsync(string userId);
        Task DemoteAdminToUserAsync(string userId);
        Task<List<string>> GetAllAdminsAsync();
        Task<bool> IsUserAdminAsync(string userId);
        Task<bool> AcceptTechnicianAsync(int id);
        Task<List<TechinicanResponse>> GetPendingTechniciansAsync();
        Task<bool> RejectTechnicianAsync(int id);
    }
}
