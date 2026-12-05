
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using ZekoPlatform.Models;
using ZekoPlatform.ViewModels;

namespace ZekoPlatform.Reprosatory
{
    public interface IAccountRepository
    {
        Task<IdentityResult> Register(RegisterViewModel RVM);
        Task<bool> Login(USerViewModel UVM);
        Task<IdentityResult> DeleteUser(string username);
        Task<List<Accounts>> GetAllUsers();
        Task SignOutAsync();
    }
}
