using Graduate.Application.Contracts.Job;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Graduate.Infrastructure.Data;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Net;


namespace Graduate.Infrastructure.Services
{
    public class JobServices(HireDataContext context) : IJobServices
    {
        private readonly HireDataContext _context = context;
        public async Task<IEnumerable<JobResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var jobs = await _context.Job.AsNoTracking().ToListAsync(cancellationToken);
            return jobs.Adapt<IEnumerable<JobResponse>>();
        }
        public async Task<JobResponse?> GetAsync(int id, CancellationToken cancellationToken = default)
        {
            var job = await _context.Job.AsNoTracking().FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
            return job.Adapt<JobResponse>();
        }
        public async Task<JobResponse> AddAsync(JobRequest jobRequest, CancellationToken cancellationToken = default)
        {

            var newJob = jobRequest.Adapt<Job>();
            _context.Job.Add(newJob);
            await _context.SaveChangesAsync(cancellationToken);

            return newJob.Adapt<JobResponse>();
        }


        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var job = await _context.Job.FindAsync(new object[] { id }, cancellationToken);
            if (job == null)
                return false;

            _context.Job.Remove(job);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<JobResponse?> UpdateAsync(int id, JobRequest jobRequest, CancellationToken cancellationToken = default)
        {
            var existingJob = await _context.Job.FindAsync(new object[] { id }, cancellationToken);
            if (existingJob == null)
                return null;

            jobRequest.Adapt(existingJob);
            _context.Job.Update(existingJob);
            await _context.SaveChangesAsync(cancellationToken);

            return existingJob.Adapt<JobResponse>();
        }

        public  async Task<JobResponse?> SearchByNameAsync(string JobName, CancellationToken cancellationToken = default)
        {
            var Job = await _context.Job
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Name == JobName , cancellationToken);
            return Job.Adapt<JobResponse>();
        }
        public int GetTotalJobs()
        {
            return _context.Job.Count();
        }
    }
}
