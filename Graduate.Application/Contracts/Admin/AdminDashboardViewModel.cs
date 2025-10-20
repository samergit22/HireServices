namespace Graduate.Application.Contracts.Admin
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalTechnicians { get; set; }
        public int TotalJobs { get; set; }
        public int TotalReviews { get; set; }
        public int MessagesCount { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
        public List<TechnicianSummary> LatestTechnicians { get; set; } = new();
        public List<MessageSummary> LatestMessages { get; set; } = new();
    }
    public class TechnicianSummary
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string ImageUrl { get; set; }
        public string Status { get; set; } = string.Empty;
    }
    public class MessageSummary
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
        public string PhoneNumber { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}