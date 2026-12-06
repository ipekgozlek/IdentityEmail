using IdentityEmail.Entities;
using IdentityEmail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using IdentityEmail.Services;

namespace IdentityEmail.Controllers
{
    public class ConfirmMailController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;

        public ConfirmMailController(UserManager<AppUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }
        public IActionResult Index(string email)
        {
            var model = new ConfirmMailViewModel { Email = email };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Index(ConfirmMailViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null || user.ValidCode != model.ConfirmCode || user.ValidCodeExpire < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Kod geçersiz veya süresi dolmuş.");
                return View(model);
            }
            user.EmailConfirmed = true;
            user.ValidCode = null;
            await _userManager.UpdateAsync(user);
            return RedirectToAction("SignIn", "Login");

        }
        [HttpPost]
        public async Task<IActionResult> ResendCode(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user != null && !user.EmailConfirmed)
            {
                Random random = new Random();
                int validationCode = random.Next(100000, 1000000);
                user.ValidCode = validationCode;
                user.ValidCodeExpire = DateTime.UtcNow.AddMinutes(5);
                await _userManager.UpdateAsync(user);
                await _emailService.SendAsync(user.Email, user.Name + " " + user.Surname, "Doğrulama Kodu", "Doğrulama Kodunuz: " + validationCode);

            }
            TempData["Message"] = "Kod tekrar gönderildi.";
            return RedirectToAction("Index", new { email });

        }
    }
}
