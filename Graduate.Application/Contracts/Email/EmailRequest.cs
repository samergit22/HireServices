namespace Graduate.Application.Contracts.Email
{
    public record EmailRequest(
        string Email,
        string ClientUrl    
    );
   
}
