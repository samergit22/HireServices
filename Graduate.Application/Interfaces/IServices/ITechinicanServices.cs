using Graduate.Application.Contracts.Techinican;
using Microsoft.AspNetCore.Http;

namespace Graduate.Application.Interfaces.IServices
{
    public interface ITechinicanServices
    {
        public Task<IEnumerable<TechinicanResponse>> AllAsync(CancellationToken cancellationToken = default);
        public Task<TechinicanResponse?> GetTechnicianByIdAsync(int id , CancellationToken cancellationToken = default);
        public Task<IEnumerable<TechinicanResponse>> GetTechnicianByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        public Task<IEnumerable<TechinicanResponse>> SearchByNameAsync(string name, CancellationToken cancellationToken = default);
        public Task<TechinicanResponse> AddAsync(TechinicanRequest technician, IFormFile NaitionalImagee, CancellationToken cancellationToken = default);
        public Task<TechinicanResponse> UpdateAsync(int id, TechinicanRequest technician, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> TogglePublishStatusAsync(int id, CancellationToken cancellationToken = default);
        int GetTotalTechnicians();
    }
}
