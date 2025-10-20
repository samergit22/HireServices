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
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }



    }

}
