using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    public class ErrorPagesController : Controller
    {
        private readonly ILogger<ErrorPagesController> _logger;

        public ErrorPagesController(ILogger<ErrorPagesController> logger)
        {
            _logger = logger;
        }

        public IActionResult Page401()
        {
            return View();
        }

        public IActionResult Page403()
        {
            return View();
        }

        public IActionResult Page404()
        {
            return View();
        }
        public IActionResult Page500()
        {
            var error = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (error != null)
            {
                _logger.LogError(error.Error, "Beklenmeyen hata. Adres: {Path}", error.Path);
            }
            return View();
        }
    }
}