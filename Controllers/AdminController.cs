using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ClearStep.Models;
using ClearStep.Services;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

namespace ClearStep.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly ILogService _logService;

        public AdminController(IAdminService adminService, ILogService logService)
        {
            _adminService = adminService;
            _logService = logService;
        }

        private UserSession? GetSession()
        {
            var data = HttpContext.Session.GetString("User");
            return data != null ? JsonSerializer.Deserialize<UserSession>(data) : null;
        }

        [HttpGet("/Admin/Dashboard")]
        public IActionResult Dashboard()
        {
            var session = GetSession();
            if (session == null || session.Role != "admin") return RedirectToAction("Login", "Home");

            var model = _adminService.GetDashboard();
            ViewBag.UserSession = session;
            return View(model);
        }

        [HttpGet("/Admin/ManageStaff")]
        public IActionResult ManageStaff()
        {
            var session = GetSession();
            if (session == null || session.Role != "admin") return RedirectToAction("Login", "Home");

            var staffList = _adminService.GetAllStaff();
            int nextNum = 1;
            var lastId = staffList
                .Select(s => s.UserId)
                .Where(id => id.StartsWith("STAFF-"))
                .OrderByDescending(id => id).FirstOrDefault();
            if (lastId != null)
            {
                var parts = lastId.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[1], out int num)) nextNum = num + 1;
            }

            var model = new StaffManageViewModel
            {
                StaffList = staffList,
                SuggestedStaffId = $"STAFF-{nextNum:D3}",
                DepartmentOptions = new List<string>
                {
                    "Registrar", "Library", "Finance", "Guidance",
                    "Laboratory", "Clinic", "Dept. Chair", "Student Affairs", "IT Department"
                }
            };
            ViewBag.UserSession = session;
            return View(model);
        }

        [HttpPost("/Admin/AddStaff")]
        public IActionResult AddStaff(StaffViewModel formModel)
        {
            _adminService.AddStaff(formModel);
            return RedirectToAction("ManageStaff");
        }

        [HttpPost("/Admin/RemoveStaff")]
        public IActionResult RemoveStaff(string staffId)
        {
            _adminService.RemoveStaff(staffId);
            return RedirectToAction("ManageStaff");
        }

        [HttpGet("/Admin/EditStaff/{staffId}")]
        public IActionResult EditStaff(string staffId)
        {
            var session = GetSession();
            if (session == null || session.Role != "admin") return RedirectToAction("Login", "Home");
            var staff = _adminService.GetStaffForEdit(staffId);
            if (staff == null) return RedirectToAction("ManageStaff");
            ViewBag.UserSession = session;
            return View(staff);
        }

        [HttpPost("/Admin/UpdateStaff")]
        public IActionResult UpdateStaff(StaffEditViewModel model)
        {
            _adminService.UpdateStaff(model);
            return RedirectToAction("ManageStaff");
        }

        [HttpGet("/Admin/ManageStudents")]
        public IActionResult ManageStudents()
        {
            var session = GetSession();
            if (session == null || session.Role != "admin") return RedirectToAction("Login", "Home");

            var students = _adminService.GetAllStudents();
            string yearPrefix = DateTime.Now.Year.ToString();
            int nextSeq = 1;
            var lastStudent = students
                .Select(s => s.StudentId)
                .Where(id => id.StartsWith(yearPrefix))
                .OrderByDescending(id => id).FirstOrDefault();
            if (lastStudent != null)
            {
                var parts = lastStudent.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[1], out int num)) nextSeq = num + 1;
            }
            string suggestedId = $"{yearPrefix}-{nextSeq:D4}";

            var model = new ManageStudentsAdminViewModel
            {
                Students = students,
                SuggestedStudentId = suggestedId,
                CourseOptions = new List<string> { "BSIT", "BSCS", "BSBA", "BSED", "BSECE", "BSCE", "BSA", "BSN", "BSTM", "BSHM" },
                YearOptions = new List<string> { "1st Year", "2nd Year", "3rd Year", "4th Year" }
            };
            ViewBag.UserSession = session;
            return View(model);
        }

        [HttpPost("/Admin/AddStudent")]
        public IActionResult AddStudent(ManageStudentsAdminViewModel form)
        {
            try
            {
                _adminService.AddStudent(form.StudentId!, form.FirstName!, form.MiddleName, form.LastName!, form.Course!, form.Year!);
                return RedirectToAction("ManageStudents");
            }
            catch (System.Exception ex)
            {
                var session = GetSession();
                var model = new ManageStudentsAdminViewModel
                {
                    Students = _adminService.GetAllStudents(),
                    SuggestedStudentId = DateTime.Now.ToString("yyyy") + "-" + DateTime.Now.ToString("MMddHHmmss"),
                    CourseOptions = new List<string> { "BSIT", "BSCS", "BSBA", "BSED", "BSECE", "BSCE", "BSA", "BSN", "BSTM", "BSHM" },
                    YearOptions = new List<string> { "1st Year", "2nd Year", "3rd Year", "4th Year" },
                    ErrorMessage = ex.Message
                };
                ViewBag.UserSession = session;
                return View("ManageStudents", model);
            }
        }

        [HttpPost("/Admin/RemoveStudent")]
        public IActionResult RemoveStudent(string studentId)
        {
            _adminService.RemoveStudent(studentId);
            return RedirectToAction("ManageStudents");
        }

        [HttpGet("/Admin/EditStudent/{studentId}")]
        public IActionResult EditStudent(string studentId)
        {
            var session = GetSession();
            if (session == null || session.Role != "admin") return RedirectToAction("Login", "Home");
            var student = _adminService.GetStudentForEdit(studentId);
            if (student == null) return RedirectToAction("ManageStudents");
            ViewBag.UserSession = session;
            return View(student);
        }

        [HttpPost("/Admin/UpdateStudent")]
        public IActionResult UpdateStudent(StudentEditViewModel model)
        {
            _adminService.UpdateStudent(model);
            return RedirectToAction("ManageStudents");
        }

        [HttpGet("/Admin/Logs")]
        public IActionResult Logs()
        {
            var session = GetSession();
            if (session == null || session.Role != "admin") return RedirectToAction("Login", "Home");
            var logEntries = _logService.GetAllLogs().Select(l => new LogEntry { Timestamp = l.Timestamp, Action = l.Action + " - " + l.Details }).ToList();
            ViewBag.UserSession = session;
            return View(logEntries);
        }

        [HttpPost("/Admin/Maintenance")]
        public IActionResult Maintenance()
        {
            _adminService.PerformMaintenance();
            return RedirectToAction("Dashboard");
        }
    }
}