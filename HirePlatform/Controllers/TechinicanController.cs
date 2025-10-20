using Graduate.Application.Contracts.Techinican;
using Graduate.Application.Interfaces.IServices;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Graduate.Infrastructure.Migrations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechinicanController : ControllerBase
    {
        private readonly ITechinicanServices _techinicanServices;
        public TechinicanController(ITechinicanServices techinicanServices)
        {
            _techinicanServices = techinicanServices;
        }
       
        [HttpGet("AllTechinican")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var techinicans = await _techinicanServices.AllAsync(cancellationToken);
            var response = techinicans.Adapt<IEnumerable<TechinicanResponse>>();
            return Ok(response);
        }

        [HttpGet("GetByID/{Id}")]
        public async Task<IActionResult> Get([FromRoute]int Id , CancellationToken cancellationToken)
        {
            var techinicans = await _techinicanServices.GetTechnicianByIdAsync(Id ,cancellationToken);
            if (techinicans == null) 
                return NotFound();

           
            return Ok(techinicans);
        }

        [HttpGet("SearchByName")]
        public async Task<IActionResult> SearchByName([FromQuery] string name, CancellationToken cancellationToken)
        {
            var technicianResponses = await _techinicanServices.SearchByNameAsync(name, cancellationToken);
            return Ok(technicianResponses); // Return 200 OK with the search results
        }

        [HttpGet("GetByUserId")]
        public async Task<IActionResult> GetByUserId([FromQuery] string userId, CancellationToken cancellationToken)
        {
            var technicianResponses = await _techinicanServices.GetTechnicianByUserIdAsync(userId, cancellationToken);
            return Ok(technicianResponses);  // Return 200 OK with technician data
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromForm]TechinicanRequest technicianRequest , IFormFile formFile , CancellationToken cancellationToken)
        {
            var technicianResponse = await _techinicanServices.AddAsync(technicianRequest , formFile , cancellationToken);
            return CreatedAtAction(nameof(Get), new { Id = technicianResponse.Id }, technicianResponse); // Return 201 Created response
        }

        [HttpPut("UpdateById")]
        public async Task<IActionResult> Update([FromRoute] int Id, [FromBody] TechinicanRequest technicianRequest, CancellationToken cancellationToken)
        {
            var updatedTechnician = await _techinicanServices.UpdateAsync(Id, technicianRequest, cancellationToken);
            if (updatedTechnician == null)
            {
                return NotFound(); // If technician not found for updating
            }
            return Ok(updatedTechnician); // Return the updated technician
        }

        [HttpDelete("DeleteById")]
        public async Task<IActionResult> Delete([FromRoute] int Id, CancellationToken cancellationToken)
        {
            var deleted = await _techinicanServices.DeleteAsync(Id, cancellationToken);
            if (!deleted)
            {
                return NotFound(); // If technician not found to delete
            }
            return NoContent(); // Return 204 No Content if successfully deleted
        }

        [HttpPatch("toggle-status")]
        public async Task<IActionResult> TogglePublishStatus([FromRoute] int Id, CancellationToken cancellationToken)
        {
            var statusToggled = await _techinicanServices.TogglePublishStatusAsync(Id, cancellationToken);
            if (!statusToggled)
            {
                return NotFound(); // If technician not found to toggle status
            }
            return NoContent(); // Return 204 No Content if status toggled successfully
        }

    }
}
