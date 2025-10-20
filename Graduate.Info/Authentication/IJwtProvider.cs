using Graduate.Data.Models;

namespace Graduate.Infrastructure.Authentication
{
    public interface IJwtProvider
    {
        (string Token, int ExpireIn) GenerateToken(User user);
        
    }
}
