using System.ComponentModel.DataAnnotations.Schema;

namespace Graduate.Data.Models
{
    public class Technician 
    {
        public int Id { get; set; }
        public string SkillDescription { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
        public string? Location { get; set; }
        public string? NationalImage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HourlyRateAtHire { get; set; }
        public bool IsActive {  get; set; }
        public TechnicianStatus Status { get; set; } 
        public string UserId { get; set; } = string.Empty;
        public int JobId { get; set; }
        public User User { get; set; } = default!;
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual Job Job { get; set; } 
    }
    public enum TechnicianStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
