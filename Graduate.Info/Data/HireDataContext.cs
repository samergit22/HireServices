using Graduate.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Infrastructure.Data
{
    //httpcontextaccessor is used to get the current user id

    public class HireDataContext(DbContextOptions<HireDataContext> options, IHttpContextAccessor httpContextAccessor) : IdentityDbContext<User>(options)
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        public DbSet<User> User { get; set; }
        public DbSet<Job> Job { get; set; }
        public DbSet<TechinicalJob> TechinicalJobs { get; set; }
        public DbSet<Review> Review { get; set; }
        public DbSet<Technician> Technicians { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        public User GetCurrentUser()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return null!;
            }

            return Users.FirstOrDefault(u => u.Id == userId)!;
        }

        public bool IsUserAdmin()
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return false;
            }

            return _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") ?? false;
        }

        public bool IsUserTechnician()
        {
            var techinican = GetCurrentUser();
            if (techinican == null)
            {
                return false;
            }
            return _httpContextAccessor.HttpContext?.User?.IsInRole("Technician") ?? false;
        }
        public bool IsUserSuperAdmin()
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return false;
            }

            return _httpContextAccessor.HttpContext?.User?.IsInRole("SuperAdmin") ?? false;
        }

        public bool IsUser()
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return false;
            }

            return _httpContextAccessor.HttpContext?.User?.IsInRole("User") ?? false;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }



    }

}
