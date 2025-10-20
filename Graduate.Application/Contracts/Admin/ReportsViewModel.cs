using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Application.Contracts.Admin
{
    public class ReportsViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalTechnicians { get; set; }
        public int TotalJobs { get; set; }
        public int TotalRequests { get; set; }
        public int TotalReviews { get; set; }
    }
}
