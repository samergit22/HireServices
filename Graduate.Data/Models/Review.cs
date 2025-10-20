using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Data.Models
{
    public sealed class Review : BaseEntity
    {
        [Range(1,5)]
        public int Rating { get; set; }
        public int TechnicianId { get; set; } 
        public string? Comments { get; set; }
        public string UserId { get; set; } = string.Empty;
        public  Technician Technician { get; set; }  
        public User User { get; set; } 
    }
}
