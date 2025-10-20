namespace Graduate.Application.Contracts.User
{
    public class UserResponse
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsTechnician { get; set; }

        public UserResponse(string id, string firstName, string lastName, string nationalId, string email, string phoneNumber, DateTime createdDate, bool isTechnician)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            NationalId = nationalId;
            Email = email;
            PhoneNumber = phoneNumber;
            CreatedDate = createdDate;
            IsTechnician = isTechnician;
        }
    }
}