using Graduate.Application.Contracts.Techinican;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Graduate.Infrastructure.Data;
using Graduate.Infrastructure.Migrations;
using Graduate.Infrastructure.Migrations.Helpers;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;


namespace Graduate.Infrastructure.Services
{
    public class TechinicanServices : ITechinicanServices
    {
        private readonly HireDataContext _context;
       
        public TechinicanServices(HireDataContext context)
        {
            _context = context;
       
        }

        //All
        public async Task<IEnumerable<TechinicanResponse>> AllAsync(CancellationToken cancellationToken = default)
        {

            var technicians = await _context.Technicians
                .Include(t => t.User)
                .Include(t => t.Job)
                .ToListAsync(cancellationToken);

            var technicianResponse = technicians.Adapt<IEnumerable<TechinicanResponse>>();

            return technicianResponse;
        }

        //Get by Id
        public async Task<TechinicanResponse?> GetTechnicianByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var technician = await _context.Technicians
                .Where(t => t.Id == id)
                .Include(t => t.Job)
                .Include(t => t.User)
                .FirstOrDefaultAsync(cancellationToken);


            return technician.Adapt<TechinicanResponse>();
        }

        public async Task<TechinicanResponse> AddAsync(TechinicanRequest technician, IFormFile NationalImagee, CancellationToken cancellationToken = default)
        {          
            string? NationalImage = null;
            if (NationalImagee != null && NationalImagee.Length > 0)
            {
                
                NationalImage = await DocumentSettings.UploadFile(NationalImagee,"uploads" );
            }
            Console.WriteLine($"File Received: {NationalImagee?.FileName ?? "No file"}");

            var technicians = technician.Adapt<Technician>();
            technicians.NationalImage = NationalImage;
            _context.Technicians.Add(technicians);
            await _context.SaveChangesAsync(cancellationToken);
            return technicians.Adapt<TechinicanResponse>();
        }

    
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {

            var technician = await _context.Technicians.FindAsync(new object[] { id }, cancellationToken);
            if (technician == null)
            {
                return false; 
            }

            _context.Technicians
                .Remove(technician);
            await _context.SaveChangesAsync(cancellationToken);
            return true; 
        }

   

        public async Task<bool> TogglePublishStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var technician = await _context.Technicians.FindAsync(new object[] { id }, cancellationToken);
            if (technician == null)
            {
                return false; 
            }

            technician.IsActive = !technician.IsActive;
            await _context.SaveChangesAsync(cancellationToken);
            return true; 
        }

        public async Task<TechinicanResponse> UpdateAsync(int id, TechinicanRequest technicianRequest, CancellationToken cancellationToken = default)
        {
            var existingTechnician = await _context.Technicians.FindAsync(new object[] { id }, cancellationToken);
            if (existingTechnician == null)
            {
                throw new KeyNotFoundException("Technician not found.");
            }

            technicianRequest.Adapt(existingTechnician);

            await _context.SaveChangesAsync(cancellationToken);

            return existingTechnician.Adapt<TechinicanResponse>();
        }

        public async Task<IEnumerable<TechinicanResponse>> GetTechnicianByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            var technician = await _context.Technicians
            .Where(t => t.UserId == userId)
            .Include(t => t.Job)
            .Include(t => t.User)
            .ToListAsync(cancellationToken);

            return technician.Adapt<IEnumerable<TechinicanResponse>>();
        }

        public async Task<IEnumerable<TechinicanResponse>> SearchByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var technicians = await _context.Technicians
        .Where(t => t.User.UserName!.Contains(name))  
                          .Include(t => t.User)
                          .Include(t => t.Job)
                          .ToListAsync(cancellationToken);

            return technicians.Adapt<IEnumerable<TechinicanResponse>>();
        }
        public int GetTotalTechnicians()
        {
            return _context.Technicians.Count();
        }
    }
}
