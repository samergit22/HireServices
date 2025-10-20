using Graduate.Application.Contracts.Job;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Application.Contracts.Admin
{
    public class UserProfileViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<JobResponse> RecentActivities { get; set; } = new();
        public List<string> Roles { get; set; } = new();
        public List<string> AvailableActions { get; set; } = new();
    }
}
