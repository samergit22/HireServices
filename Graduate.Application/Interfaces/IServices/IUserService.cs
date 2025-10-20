using Graduate.Application.Contracts.Authorization;
using Graduate.Application.Contracts.Email;
using Graduate.Application.Contracts.User;
using Graduate.Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace Graduate.Application.Interfaces.IServices
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetUsers();
        Task<User?> GetUser(string Id);
        Task<UserResponse> Add(UserRequest user, string password);
        Task<bool> UpdateAsync(string Id, User user , CancellationToken cancellationToken = default);
       Task<bool> DeleteAsync(string Id, CancellationToken cancellationToken = default);
        Task<LoginResponse> GetTokenAsync(string email, string password, CancellationToken cancellationToken);
        Task<IActionResult> AuthnticateEmail(EmailRequest email);
        Task<IEnumerable<User>> FindUsersByNameAsync(string name);
        int GetTotalUsers();
    }
}