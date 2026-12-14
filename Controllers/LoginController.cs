using IdentityEmail.Entities;
using IdentityEmail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;

        public LoginController(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(UserLoginViewModel userLoginViewModel)
        {
            if (!ModelState.IsValid) return View(userLoginViewModel);
                var result = await _signInManager.PasswordSignInAsync(
                userLoginViewModel.Username,
                userLoginViewModel.Password,
                userLoginViewModel.RememberMe,
                true);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Dashboard");  
            }
            else if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Başarısız giriş Kullanıcı hesabı bir süreliğine kilitlendi");
            }
            else if (result.IsNotAllowed)
            {
                ModelState.AddModelError("", "Önce mail adresinizi doğrulamanız gerekmekte!");
            }
            else 
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            }
            return View(userLoginViewModel);


        }

        [HttpPost]    
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("SignIn", "Login");
        }
    }

}