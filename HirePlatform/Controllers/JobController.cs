using Graduate.Application.Contracts.Job;
using Graduate.Application.Interfaces.IServices;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Graduate.Infrastructure.Migrations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobServices _jobServices;

        public JobController(IJobServices jobServices)
        {
            _jobServices = jobServices;
        }

        // GET: api/Job
        [HttpGet("AllJobs")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var jobs = await _jobServices.GetAllAsync(cancellationToken);
            return Ok(jobs);
        }

        // GET: api/Job/{id}
        [HttpGet("GetByID/{id}")]
        public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
        {
            var job = await _jobServices.GetAsync(id, cancellationToken);
            if (job == null)
                return NotFound(new { message = "Job not found" });

            return Ok(job);
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        // POST: api/Job
        [HttpPost("AddNewJob")]
        public async Task<IActionResult> Add([FromBody] JobRequest jobRequest, CancellationToken cancellationToken)
        {
           
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var jobResponse = await _jobServices.AddAsync(jobRequest, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = jobResponse.Id }, jobResponse.Adapt<JobResponse>());
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        // PUT: api/Job/{id}
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] JobRequest jobRequest, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedJob = await _jobServices.UpdateAsync(id, jobRequest, cancellationToken);
            if (updatedJob == null)
                return NotFound(new { message = "Job not found" });

            return Ok(updatedJob);
        }

        // DELETE: api/Job/{id}
        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _jobServices.DeleteAsync(id, cancellationToken);
            if (!result)
                return NotFound(new { message = "Job not found" });

            return NoContent();
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchByName([FromQuery] string jobName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(jobName))
            {
                return BadRequest("Job name is required.");
            }

            var job = await _jobServices.SearchByNameAsync(jobName, cancellationToken);

            if (job == null)
            {
                return NotFound($"Job with name '{jobName}' not found.");
            }

            return Ok(job);
        }
    }
}
