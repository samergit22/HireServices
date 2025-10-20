using Graduate.Application.Contracts.Authorization;
using Graduate.Data.Models;
using Graduate.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Graduate.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly HireDataContext _hireDataContext;

        public AccountController(SignInManager<User> signInManager,
            UserManager<User> userManager,
            HireDataContext hireDataContext)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _hireDataContext = hireDataContext;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password,model.RememberMe, false);
                    if (result.Succeeded)
                    {
                        if (await _userManager.IsInRoleAsync(user, "Admin"))
                        {
                            return RedirectToAction("Dashboard", "Admin");
                        }
                        else if (await _userManager.IsInRoleAsync(user, "SuperAdmin"))
                        {
                            return RedirectToAction("Dashboard", "SuperAdmin");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
        [HttpGet]
        public IActionResult AccessDenied(string returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        public async Task<IActionResult> Notifications()
        {
            var userId = _userManager.GetUserId(User);

            var notifications = await _hireDataContext.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notifications);
        }
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notification = await _hireDataContext.Notifications.FindAsync(id);
            if (notification == null || notification.UserId != _userManager.GetUserId(User))
                return NotFound();

            notification.IsRead = true;
            await _hireDataContext.SaveChangesAsync();

            return RedirectToAction("Notifications");
        }
    }
}
