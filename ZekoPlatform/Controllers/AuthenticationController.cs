using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.Intrinsics.Arm;
using ZekoPlatform.Reprosatory;
using ZekoPlatform.ViewModels;

namespace ZekoPlatform.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly IAccountRepository accountRepository;

        public AuthenticationController(IAccountRepository accountRepository)
        {
            this.accountRepository = accountRepository;
        }

       

        [HttpGet]
        public IActionResult Login()
        {
          return View("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveLogin(USerViewModel UVM)
        {
            bool result = await accountRepository.Login(UVM);

            if (result)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("","Invalid username or password.");
            return View("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await accountRepository.SignOutAsync();

            return RedirectToAction("Login");
        }
    }
}