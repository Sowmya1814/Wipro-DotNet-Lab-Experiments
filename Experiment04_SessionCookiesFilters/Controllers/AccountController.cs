using Microsoft.AspNetCore.Mvc;
using Experiment04_SessionCookiesFilters.Models;
using Experiment04_SessionCookiesFilters.Filters;

namespace Experiment04_SessionCookiesFilters.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            var model = new LoginViewModel
            {
                Username = Request.Cookies["RememberedUsername"]
                           ?? string.Empty,

                RememberMe = Request.Cookies.ContainsKey(
                    "RememberedUsername")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Demo credentials
            if (model.Username == "admin" &&
                model.Password == "Admin@123")
            {
                HttpContext.Session.SetString(
                    "LoggedInUser", model.Username);

                if (model.RememberMe)
                {
                    var options = new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(7),
                        HttpOnly = true,
                        IsEssential = true,
                        Secure = Request.IsHttps,
                        SameSite = SameSiteMode.Lax
                    };

                    Response.Cookies.Append(
                        "RememberedUsername",
                        model.Username,
                        options);
                }
                else
                {
                    Response.Cookies.Delete("RememberedUsername");
                }

                return RedirectToAction(nameof(Dashboard));
            }

            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password");

            return View(model);
        }

       [SessionAuthorizationFilter]
        public IActionResult Dashboard()
        {
            ViewBag.Username = HttpContext.Session
                .GetString("LoggedInUser");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(nameof(Login));
        }
    }
}