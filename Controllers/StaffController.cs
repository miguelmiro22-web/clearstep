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
    public class StaffController : Controller
    {
        private readonly IStaffService _staffService;
        private readonly IWebHostEnvironment _env;

        public StaffController(IStaffService staffService, IWebHostEnvironment env)
        {
            _staffService = staffService;
            _env = env;
        }

        private UserSession GetSession()
        {
            var data = HttpContext.Session.GetString("User");
            return data != null ? JsonSerializer.Deserialize<UserSession>(data)! : new UserSession();
        }

        [HttpGet("/Staff/Dashboard")]
        public IActionResult Dashboard()
        {
            var session = GetSession();
            if (session.Role != "staff") return RedirectToAction("Login", "Home");
            var model = _staffService.GetDashboard(session.StudentId);
            model.User = session;
            ViewBag.UserSession = session;
            ViewData["ActivePage"] = "Dashboard";
            return View(model);
        }

        [HttpGet("/Staff/ManageStudents")]
        public IActionResult ManageStudents(string? search, string? filterStatus)
        {
            var session = GetSession();
            if (session.Role != "staff") return RedirectToAction("Login", "Home");
            var model = _staffService.GetManageStudents(session.StudentId, search, filterStatus);
            model.User = session;
            ViewBag.UserSession = session;
            ViewData["ActivePage"] = "ManageStudents";
            return View(model);
        }

        [HttpPost("/Staff/UpdateStatus")]
        public IActionResult UpdateStatus(UpdateStatusViewModel model)
        {
            var session = GetSession();
            if (session.Role != "staff") return RedirectToAction("Login", "Home");
            _staffService.UpdateStudentStatus(model.StudentId, model.NewStatus, model.Remarks ?? "", session.StudentId);
            TempData["SuccessMessage"] = $"Student {model.StudentId} updated to {model.NewStatus}.";
            return RedirectToAction("ManageStudents");
        }

        [HttpGet("/Staff/Reports")]
        public IActionResult Reports()
        {
            var session = GetSession();
            if (session.Role != "staff") return RedirectToAction("Login", "Home");
            var model = _staffService.GetReports(session.StudentId);
            model.User = session;
            ViewBag.UserSession = session;
            ViewData["ActivePage"] = "Reports";
            return View(model);
        }

        [HttpGet("/Staff/Settings")]
        public IActionResult Settings()
        {
            var session = GetSession();
            if (session.Role != "staff") return RedirectToAction("Login", "Home");
            var model = _staffService.GetSettings(session.StudentId);
            model.User = session;
            ViewBag.UserSession = session;
            return View(model);
        }

        [HttpPost("/Staff/Settings")]
        public IActionResult Settings(StaffSettingsViewModel model, IFormFile? profilePicture)
        {
            var session = GetSession();
            if (session.Role != "staff") return RedirectToAction("Login", "Home");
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
                    _staffService.UpdateProfilePicture(session.StudentId, fileName);
                    session.ProfilePicture = fileName;
                }

                _staffService.SaveSettings(model);

                session.FullName = $"{model.FirstName} {model.MiddleName} {model.LastName}".Trim();
                HttpContext.Session.SetString("User", JsonSerializer.Serialize(session));

                model.SuccessMessage = "Settings saved successfully.";
            }
            catch (Exception ex)
            {
                model.SuccessMessage = "Error: " + ex.Message;
            }

            return View(model);
        }
    }
}