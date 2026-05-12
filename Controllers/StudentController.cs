using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ClearStep.Models;
using ClearStep.Services;
using System.Text.Json;
using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace ClearStep.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IWebHostEnvironment _env;

        public StudentController(IStudentService studentService, IWebHostEnvironment env)
        {
            _studentService = studentService;
            _env = env;
        }

        private UserSession GetSession()
        {
            var data = HttpContext.Session.GetString("User");
            return data != null ? JsonSerializer.Deserialize<UserSession>(data)! : new UserSession();
        }

        [HttpGet("/Student/Dashboard")]
        public IActionResult Dashboard()
        {
            var session = GetSession();
            if (session.Role != "student") return RedirectToAction("Login", "Home");
            var model = _studentService.GetDashboard(session.StudentId);
            model.User = session;
            ViewBag.UserSession = session;
            ViewData["ActivePage"] = "Dashboard";
            return View(model);
        }

        [HttpGet("/Student/MyClearance")]
        public IActionResult MyClearance()
        {
            var session = GetSession();
            if (session.Role != "student") return RedirectToAction("Login", "Home");
            var model = _studentService.GetMyClearance(session.StudentId);
            model.User = session;
            ViewBag.UserSession = session;
            ViewData["ActivePage"] = "MyClearance";
            return View(model);
        }

        [HttpGet("/Student/Notifications")]
        public IActionResult Notifications()
        {
            var session = GetSession();
            if (session.Role != "student") return RedirectToAction("Login", "Home");
            var model = _studentService.GetNotifications(session.StudentId);
            model.User = session;
            ViewBag.UserSession = session;
            ViewData["ActivePage"] = "Notifications";
            return View(model);
        }

        [HttpGet("/Student/Settings")]
        public IActionResult Settings()
        {
            var session = GetSession();
            if (session.Role != "student") return RedirectToAction("Login", "Home");
            var model = _studentService.GetSettings(session.StudentId);
            model.User = session;
            ViewBag.UserSession = session;
            return View(model);
        }

        [HttpPost("/Student/Settings")]
        public IActionResult Settings(StudentSettingsViewModel model, IFormFile? profilePicture)
        {
            var session = GetSession();
            if (session.Role != "student") return RedirectToAction("Login", "Home");
            model.User = session;
            ViewBag.UserSession = session;

            try
            {
                if (profilePicture != null && profilePicture.Length > 0)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePicture.FileName);
                    var filePath = Path.Combine(uploads, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        profilePicture.CopyTo(stream);
                    }
                    _studentService.UpdateProfilePicture(session.StudentId, fileName);
                    session.ProfilePicture = fileName;
                }

                _studentService.SaveSettings(model);

                session.FullName = $"{model.FirstName} {model.MiddleName} {model.LastName}".Trim();
                HttpContext.Session.SetString("User", JsonSerializer.Serialize(session));

                model.SuccessMessage = "Profile updated successfully.";
            }
            catch (Exception ex)
            {
                model.SuccessMessage = "Error: " + ex.Message;
            }

            return View(model);
        }
    }
}