using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ClearStep.Models;
using ClearStep.Services;
using System.Text.Json;

namespace ClearStep.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAuthService _authService;

        public HomeController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet("/")]
        [HttpGet("/Home/Login")]
        // ✅ Change default role to "admin" or leave as "student"
        public IActionResult Login()
        {
            return View(new LoginViewModel { Role = "student" });
        }

        [HttpPost("/Home/Login")]
        public IActionResult Login(LoginViewModel model)
        {
            var session = _authService.Login(model.UserId, model.Password, model.Role);

            if (session == null)
            {
                model.ErrorMessage = "Invalid credentials.";
                return View(model);
            }

            HttpContext.Session.SetString("User", JsonSerializer.Serialize(session));

            return session.Role switch
            {
                "student" => RedirectToAction("Dashboard", "Student"),
                "staff" => RedirectToAction("Dashboard", "Staff"),
                "admin" => RedirectToAction("Dashboard", "Admin"),
                _ => RedirectToAction("Login")
            };
        }

        [HttpGet("/Home/Logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}