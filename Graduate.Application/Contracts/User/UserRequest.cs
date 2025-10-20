namespace Graduate.Application.Contracts.User
{
    public record UserRequest(
     string FirstName,
     string LastName,
     string Email,
     string Password,
     string NationalId,
     string PhoneNumber,
     bool IsTechnician
    );
}
 