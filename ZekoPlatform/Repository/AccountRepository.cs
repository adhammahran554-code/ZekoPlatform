using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using ZekoPlatform.Models;
using ZekoPlatform.Reprosatory;
using ZekoPlatform.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ZekoPlatform.Reposatory
{
    public class AccountRepository : IAccountRepository
    {
        private readonly SignInManager<Accounts> signInManager;
        private readonly UserManager<Accounts> userManager;

        public AccountRepository(SignInManager<Accounts> signInManager, UserManager<Accounts> userManager)
        {
            this.signInManager = signInManager;     this.userManager = userManager;
        }

        public async Task<IdentityResult> Register(RegisterViewModel RVM)
        {
            Accounts accounts = new Accounts
            {
                UserName = RVM.username,
                Grade = RVM.grade,
                name = RVM.name
            };
            return await userManager.CreateAsync(accounts, RVM.password);
        }

        

        public async Task<IdentityResult> DeleteUser(string username)
        {
            var user = await userManager.FindByNameAsync(username);

            if (user == null)
                return IdentityResult.Failed(
                    new IdentityError { Description = "User not found" });


            return await userManager.DeleteAsync(user);
        }


        public async Task<bool> Login(USerViewModel UVM)
        {
            var user = await userManager.FindByNameAsync(UVM.username);

            if (user == null)
                return false;

            var result = await signInManager.PasswordSignInAsync(
                user,
                UVM.password,
                UVM.rememberme,
                lockoutOnFailure: true
            );

            if (!result.Succeeded)
                return false;

            var claims = new List<Claim>
    {
        new Claim("FullName", user.name ?? ""),
        new Claim("Grade", user.Grade?.ToString() ?? "")
    };

            var existingClaims = await userManager.GetClaimsAsync(user);

            foreach (var claim in claims)
            {
                var existingClaim = existingClaims
                    .FirstOrDefault(c => c.Type == claim.Type);

                if (existingClaim == null)
                {
                    await userManager.AddClaimAsync(user, claim);
                }
                else if (existingClaim.Value != claim.Value)
                {
                    await userManager.ReplaceClaimAsync(
                        user, existingClaim, claim);
                }
            }

            await signInManager.RefreshSignInAsync(user);

            return true;
        }

        public async Task<List<Accounts>> GetAllUsers()
        {
            return await userManager.Users.ToListAsync();
        }
        public async Task SignOutAsync()
        {
            await signInManager.SignOutAsync();
        }
    }
}
