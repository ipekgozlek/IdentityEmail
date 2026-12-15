using IdentityEmail.Entities;
using IdentityEmail.Models;
using IdentityEmail.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    public class PasswordController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<PasswordController> _logger;

        public PasswordController(UserManager<AppUser> userManager, IEmailService emailService, ILogger<PasswordController> logger)
        {
            _userManager = userManager;
            _emailService = emailService;
            _logger = logger;
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null && user.EmailConfirmed)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var link = Url.Action("ResetPassword", "Password",
                    new { email = user.Email, token = token }, Request.Scheme);

                try
                {
                    await _emailService.SendAsync(user.Email, user.Name + " " + user.Surname,
                        "Şifre Sıfırlama",
                        "Şifrenizi sıfırlamak için bağlantıya tıklayın (30 dakika geçerli):\n\n" + link);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Şifre sıfırlama maili gönderilemedi: {Email}", user.Email);
                }
            }

            TempData["Message"] = "Bu e-posta kayıtlıysa şifre sıfırlama bağlantısı gönderildi.";
            return RedirectToAction("ForgotPassword");
        }

        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token)) return BadRequest();

            var model = new ResetPasswordViewModel { Email = email, Token = token };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Bağlantı geçersiz veya süresi dolmuş.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["Success"] = "Şifreniz sıfırlandı. Yeni şifrenizle giriş yapabilirsiniz.";
                return RedirectToAction("SignIn", "Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }
    }
}