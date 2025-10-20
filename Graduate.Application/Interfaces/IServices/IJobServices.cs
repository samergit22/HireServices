using Graduate.Application.Contracts.Job;

namespace Graduate.Application.Interfaces.IServices
{
    public interface IJobServices
    {
        Task<IEnumerable<JobResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<JobResponse?> GetAsync(int id, CancellationToken cancellationToken = default);
        Task<JobResponse> AddAsync(JobRequest job, CancellationToken cancellationToken = default);
        Task<JobResponse?> SearchByNameAsync(string JobName, CancellationToken cancellationToken = default);
        Task<JobResponse> UpdateAsync(int id,JobRequest job, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        int GetTotalJobs();
    }
}
