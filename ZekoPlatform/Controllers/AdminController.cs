
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZekoPlatform.Models;
using ZekoPlatform.Reprosatory;
using ZekoPlatform.ViewModels;

namespace ZekoPlatform.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAccountRepository accountRepository;

        public AdminController(IAccountRepository accountRepository)
        {
            this.accountRepository = accountRepository;
        }

        [HttpGet]
        public IActionResult AddstudentView()
        {
            return View("AddstudentView");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUSer()
        {
            var accounts = await accountRepository.GetAllUsers();
            return View("GetAllUSer", accounts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel RVM)
        {
            if (!ModelState.IsValid)
                return View("AddstudentView", RVM);

            var result = await accountRepository.Register(RVM);

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("password", error.Description);
            }

            return View("AddstudentView", RVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deleteaccount(string username)
        {
            var result = await accountRepository.DeleteUser(username);

            if (result.Succeeded)
            {
                return RedirectToAction("GetAllUSer");
            }

            return RedirectToAction("GetAllUSer");
        }
    }
}
