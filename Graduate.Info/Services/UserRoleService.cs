using Graduate.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Info.Services
{
    public class UserRoleService
    {
        
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserRoleService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsAdmin()
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") ?? false;
        }

        public bool IsTechnician()
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole("Techinican") ?? false;
        }

        public bool IsSuperAdmin()
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole("SuperAdmin") ?? false;
        }

        public bool IsUser()
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole("User") ?? false;
        }
    }
}
