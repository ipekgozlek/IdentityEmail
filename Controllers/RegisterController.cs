using IdentityEmail.Entities;
using IdentityEmail.Models;
using IdentityEmail.Services;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;



namespace IdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(IEmailService emailService, UserManager<AppUser> userManager)
        {
            _emailService = emailService;
            _userManager = userManager;
        }
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignUp(UserRegisterViewModel userRegisterViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(userRegisterViewModel);
            }

            Random random = new Random();
            int validationCode = random.Next(100000, 1000000);

            AppUser appUser = new AppUser()
            {
                Name = userRegisterViewModel.Name,
                Surname = userRegisterViewModel.Surname,
                Email = userRegisterViewModel.Email,
                UserName = userRegisterViewModel.Username,
                ValidCode = validationCode,
                ValidCodeExpire = DateTime.UtcNow.AddMinutes(5)

            };
            var result = await _userManager.CreateAsync(appUser, userRegisterViewModel.Password);

            if (result.Succeeded)
            {

               await _emailService.SendAsync(userRegisterViewModel.Email, userRegisterViewModel.Name + " " + userRegisterViewModel.Surname, "Doğrulama Kodu", "Doğrulama Kodunuz: " + validationCode);
                return RedirectToAction("Index", "ConfirmMail", new { email = appUser.Email });
            }
            foreach(var item in result.Errors)
            {
                ModelState.AddModelError("", item.Description);
            }
            return View(userRegisterViewModel);
        }
    }
}
