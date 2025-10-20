using Graduate.Application.Contracts.Techinican;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Graduate.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Graduate.Info.Services
{
    public class AdminManagementService : IAdminManagementService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly HireDataContext _hireDataContext;

        public AdminManagementService(UserManager<User> userManager, 
            RoleManager<IdentityRole> roleManager,
            HireDataContext hireDataContext)
            
        {
            _hireDataContext = hireDataContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task PromoteUserToAdminAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found");
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                throw new Exception("User is already an Admin");
            }

            await _userManager.AddToRoleAsync(user, "Admin");
        }

        public async Task DemoteAdminToUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found");
            }

            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                throw new Exception("User is not an Admin");
            }

            var result = await _userManager.RemoveFromRoleAsync(user, "Admin");
            if (!result.Succeeded)
            {
                throw new Exception("Failed to demote admin to user.");
            }
           
        }
        public async Task<List<string>> GetAllAdminsAsync()
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync("Admin");
            return usersInRole.Select(u => u.UserName!).ToList();
        }

        public async Task<bool> IsUserAdminAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            return await _userManager.IsInRoleAsync(user, "Admin");
        }
        public async Task<bool> AcceptTechnicianAsync(int id)
        {
            var technician = await _hireDataContext.Technicians.FindAsync(id);
            if (technician == null)
                return false;

            technician.Status = TechnicianStatus.Approved;
            technician.IsActive = true;

            var user = await _userManager.FindByIdAsync(technician.UserId);
            await _userManager.AddToRoleAsync(user, "Technician");
            await _hireDataContext.SaveChangesAsync();
            await SendNotificationAsync(technician.UserId, "Your application has been accepted.");
            return true;
        }
        public async Task<List<TechinicanResponse>> GetPendingTechniciansAsync()
        {
            var technicians = await _hireDataContext.Technicians
                .Include(t => t.User)
                .Include(t => t.Job)
                .Where(t => t.Status == TechnicianStatus.Pending)
                .Select(t => new TechinicanResponse
                (t.Id,
                 t.JobId,
                 t.Job.Name,
                 t.Status,
                 t.User.UserName,
                 t.User.FirstName,
                 t.User.Email,
                 t.SkillDescription,
                 t.ExperienceYears,
                 t.Location,
                 t.HourlyRateAtHire,
                 t.NationalImage,
                 t.UserId))
                .ToListAsync();

            return technicians;
        }
        public async Task<bool> RejectTechnicianAsync(int id)
        {
            var technician = await _hireDataContext.Technicians.FindAsync(id);
            if (technician == null)
                return false;
            technician.Status = TechnicianStatus.Approved;
            technician.IsActive = false;

            await _hireDataContext.SaveChangesAsync();
            return true;
        }
        private async Task SendNotificationAsync(string userId, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _hireDataContext.Notifications.AddAsync(notification);
            
            await _hireDataContext.SaveChangesAsync();
        }
    }
}
