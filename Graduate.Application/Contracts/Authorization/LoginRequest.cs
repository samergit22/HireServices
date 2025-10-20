namespace Graduate.Application.Contracts.Authorization
{
    public record LoginRequest(
        string Email,
        string Password,
        bool RememberMe = false
        );
    
}
