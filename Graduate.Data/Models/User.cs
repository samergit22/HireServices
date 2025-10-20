using Microsoft.AspNetCore.Identity;

namespace Graduate.Data.Models
{
    public sealed class User : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NationalId {  get; set; } = String.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public Technician? Technician { get; set; }
        public string? ProfileImage { get; set; }
        public bool RememberMe { get; set; } 
        public bool IsTechnician { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
