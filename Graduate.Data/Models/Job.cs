using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Data.Models
{
    //[frontend => static job]
    public sealed class Job 
    {
        public int Id { get; set; } 
        public string Name {  get; set; } = string.Empty;
        public string Dscription { get; set; } = string.Empty;
        public ICollection<Technician> Technicians { get; set; } = new List<Technician>();

    }
}
