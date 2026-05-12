using System;
using System.Collections.Generic;
using System.Linq;
using ClearStep.Data;
using ClearStep.Models;
using ClearStep.Models.Entities;

namespace ClearStep.Services
{
    public class AdminService : IAdminService
    {
        private readonly ClearStepDbContext _context;
        private readonly ILogService _logService;

        public AdminService(ClearStepDbContext context, ILogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public AdminDashboardViewModel GetDashboard()
        {
            var totalStudents = _context.Users.Count(u => u.Role == "student");
            var totalStaff = _context.Users.Count(u => u.Role == "staff");
            var clearedStudents = _context.ClearanceRecords
                .GroupBy(c => c.StudentId)
                .Count(g => g.All(r => r.Status == "Cleared"));

            return new AdminDashboardViewModel
            {
                TotalStudents = totalStudents,
                TotalStaff = totalStaff,
                ClearedStudents = clearedStudents
            };
        }

        public List<StaffViewModel> GetAllStaff()
        {
            return _context.Users
                .Where(u => u.Role == "staff")
                .Select(u => new StaffViewModel
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Department = u.Department ?? "",
                    Role = "staff"
                }).ToList();
        }

        public void AddStaff(StaffViewModel model)
        {
            // ... (same as before, trim etc.)
            if (string.IsNullOrWhiteSpace(model.UserId) || string.IsNullOrWhiteSpace(model.FirstName) ||
                string.IsNullOrWhiteSpace(model.LastName) || string.IsNullOrWhiteSpace(model.Department))
                throw new Exception("All required fields must be filled.");

            if (_context.Users.Any(u => u.UserId == model.UserId.Trim()))
                throw new Exception("Staff ID already exists.");

            string middle = string.IsNullOrWhiteSpace(model.MiddleName) ? "" : " " + model.MiddleName.Trim();
            string fullName = $"{model.FirstName.Trim()}{middle} {model.LastName.Trim()}";

            var staff = new User
            {
                UserId = model.UserId.Trim(),
                FullName = fullName,
                Role = "staff",
                Department = model.Department.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123")
            };
            _context.Users.Add(staff);

            // Add missing clearance records for all students for this department
            var allStudentIds = _context.Users.Where(u => u.Role == "student").Select(u => u.UserId).ToList();
            foreach (var studentId in allStudentIds)
            {
                bool exists = _context.ClearanceRecords.Any(c => c.StudentId == studentId && c.Department == model.Department.Trim());
                if (!exists)
                {
                    _context.ClearanceRecords.Add(new ClearanceRecord
                    {
                        StudentId = studentId,
                        Department = model.Department.Trim(),
                        StaffInCharge = "",
                        Status = "Pending",
                        Remarks = "Awaiting clearance",
                        LastUpdated = DateTime.UtcNow
                    });
                }
            }

            _context.SaveChanges();

            _logService.Log("Admin added staff",
                actorUserId: "admin", actorName: "Administrator", actorRole: "admin",
                affectedUserId: model.UserId, affectedUserName: fullName,
                details: $"Department: {model.Department}");
        }

        public void RemoveStaff(string staffId)
        {
            var staff = _context.Users.FirstOrDefault(u => u.UserId == staffId && u.Role == "staff");
            if (staff != null)
            {
                _context.Users.Remove(staff);
                _context.SaveChanges();
                _logService.Log("Admin removed staff",
                    actorUserId: "admin", actorName: "Administrator", actorRole: "admin",
                    affectedUserId: staffId, affectedUserName: staff.FullName,
                    details: $"Department: {staff.Department}");
            }
        }

        public StaffEditViewModel? GetStaffForEdit(string staffId)
        {
            var staff = _context.Users.FirstOrDefault(u => u.UserId == staffId && u.Role == "staff");
            if (staff == null) return null;

            var parts = staff.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string first = parts.Length > 0 ? parts[0] : "";
            string last = parts.Length > 1 ? parts[^1] : "";
            string middle = parts.Length > 2 ? string.Join(" ", parts[1..^1]) : "";

            return new StaffEditViewModel
            {
                UserId = staff.UserId,
                FirstName = first,
                MiddleName = middle,
                LastName = last,
                Department = staff.Department ?? "",
                DepartmentOptions = new List<string>
                {
                    "Registrar", "Library", "Finance", "Guidance",
                    "Laboratory", "Clinic", "Dept. Chair", "Student Affairs", "IT Department"
                }
            };
        }

        public void UpdateStaff(StaffEditViewModel model)
        {
            var staff = _context.Users.FirstOrDefault(u => u.UserId == model.UserId && u.Role == "staff");
            if (staff == null) throw new Exception("Staff not found.");

            string oldDept = staff.Department ?? "";
            string middle = string.IsNullOrWhiteSpace(model.MiddleName) ? "" : " " + model.MiddleName.Trim();
            staff.FullName = $"{model.FirstName.Trim()}{middle} {model.LastName.Trim()}";
            staff.Department = model.Department.Trim();

            if (oldDept != model.Department.Trim())
            {
                var allStudentIds = _context.Users.Where(u => u.Role == "student").Select(u => u.UserId).ToList();
                foreach (var studentId in allStudentIds)
                {
                    bool exists = _context.ClearanceRecords.Any(c => c.StudentId == studentId && c.Department == model.Department.Trim());
                    if (!exists)
                    {
                        _context.ClearanceRecords.Add(new ClearanceRecord
                        {
                            StudentId = studentId,
                            Department = model.Department.Trim(),
                            StaffInCharge = "",
                            Status = "Pending",
                            Remarks = "Awaiting clearance",
                            LastUpdated = DateTime.UtcNow
                        });
                    }
                }
            }
            _context.SaveChanges();

            _logService.Log("Admin edited staff",
                actorUserId: "admin", actorName: "Administrator", actorRole: "admin",
                affectedUserId: model.UserId, affectedUserName: staff.FullName,
                details: $"Department changed from {oldDept} to {staff.Department}");
        }

        public List<LogEntry> GetLogs() // admin views logs via ILogService, but we can keep this for backward compat
        {
            return _logService.GetRecentLogs().Select(l => new LogEntry { Timestamp = l.Timestamp, Action = l.Action + " - " + l.Details }).ToList();
        }

        public void PerformMaintenance()
        {
            var oldNotifs = _context.Notifications.Where(n => n.CreatedAt < DateTime.UtcNow.AddDays(-30));
            _context.Notifications.RemoveRange(oldNotifs);
            _context.SaveChanges();
        }

        // ────── Students ──────
        public List<StudentRecord> GetAllStudents()
        {
            return _context.Users
                .Where(u => u.Role == "student")
                .Select(u => new StudentRecord
                {
                    StudentId = u.UserId,
                    Name = u.FullName,
                    CourseYear = u.Course ?? "",
                    Status = "Active",
                    LastUpdated = ""
                }).ToList();
        }

        public void AddStudent(string studentId, string firstName, string? middleName, string lastName, string course, string year)
        {
            if (string.IsNullOrWhiteSpace(studentId) || string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(course) || string.IsNullOrWhiteSpace(year))
                throw new Exception("All fields are required.");

            if (_context.Users.Any(u => u.UserId == studentId.Trim()))
                throw new Exception("Student ID already exists.");

            string middle = string.IsNullOrWhiteSpace(middleName) ? "" : " " + middleName.Trim();
            string fullName = $"{firstName.Trim()}{middle} {lastName.Trim()}";
            string courseYear = $"{course.Trim()} {year.Trim()}";

            var student = new User
            {
                UserId = studentId.Trim(),
                FullName = fullName,
                Role = "student",
                Course = courseYear,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("student123")
            };
            _context.Users.Add(student);

            var allDepartments = _context.Users
                .Where(u => u.Role == "staff")
                .Select(u => u.Department)
                .Where(d => !string.IsNullOrEmpty(d))
                .Distinct()
                .ToList();

            foreach (var dept in allDepartments)
            {
                _context.ClearanceRecords.Add(new ClearanceRecord
                {
                    StudentId = studentId.Trim(),
                    Department = dept!,
                    StaffInCharge = "",
                    Status = "Pending",
                    Remarks = "Awaiting clearance",
                    LastUpdated = DateTime.UtcNow
                });
            }

            _context.SaveChanges();

            _logService.Log("Admin added student",
                actorUserId: "admin", actorName: "Administrator", actorRole: "admin",
                affectedUserId: studentId, affectedUserName: fullName,
                details: $"Course: {courseYear}");
        }

        public void RemoveStudent(string studentId)
        {
            var student = _context.Users.FirstOrDefault(u => u.UserId == studentId && u.Role == "student");
            if (student != null)
            {
                _context.Users.Remove(student);
                _context.SaveChanges();
                _logService.Log("Admin removed student",
                    actorUserId: "admin", actorName: "Administrator", actorRole: "admin",
                    affectedUserId: studentId, affectedUserName: student.FullName);
            }
        }

        public StudentEditViewModel? GetStudentForEdit(string studentId)
        {
            var student = _context.Users.FirstOrDefault(u => u.UserId == studentId && u.Role == "student");
            if (student == null) return null;

            var parts = student.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string first = parts.Length > 0 ? parts[0] : "";
            string last = parts.Length > 1 ? parts[^1] : "";
            string middle = parts.Length > 2 ? string.Join(" ", parts[1..^1]) : "";

            string course = "", year = "";
            if (!string.IsNullOrEmpty(student.Course))
            {
                var courseParts = student.Course.Split(' ');
                if (courseParts.Length >= 2)
                {
                    course = string.Join(" ", courseParts.Take(courseParts.Length - 1));
                    year = courseParts.Last();
                }
                else course = student.Course;
            }

            return new StudentEditViewModel
            {
                StudentId = student.UserId,
                FirstName = first,
                MiddleName = middle,
                LastName = last,
                Course = course,
                Year = year,
                CourseOptions = new List<string> { "BSIT", "BSCS", "BSBA", "BSED", "BSECE", "BSCE", "BSA", "BSN", "BSTM", "BSHM" },
                YearOptions = new List<string> { "1st Year", "2nd Year", "3rd Year", "4th Year" }
            };
        }

        public void UpdateStudent(StudentEditViewModel model)
        {
            var student = _context.Users.FirstOrDefault(u => u.UserId == model.StudentId && u.Role == "student");
            if (student == null) throw new Exception("Student not found.");

            string middle = string.IsNullOrWhiteSpace(model.MiddleName) ? "" : " " + model.MiddleName.Trim();
            student.FullName = $"{model.FirstName.Trim()}{middle} {model.LastName.Trim()}";
            student.Course = $"{model.Course.Trim()} {model.Year.Trim()}";
            _context.SaveChanges();

            _logService.Log("Admin edited student",
                actorUserId: "admin", actorName: "Administrator", actorRole: "admin",
                affectedUserId: model.StudentId, affectedUserName: student.FullName,
                details: $"Course: {student.Course}");
        }
    }
}