using System;
using System.Collections.Generic;
using System.Linq;
using ClearStep.Data;
using ClearStep.Models;
using ClearStep.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClearStep.Services
{
    public class StaffService : IStaffService
    {
        private readonly ClearStepDbContext _context;
        private readonly ILogService _logService;

        public StaffService(ClearStepDbContext context, ILogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public StaffDashboardViewModel GetDashboard(string staffId)
        {
            var staff = _context.Users.Find(staffId);
            if (staff == null) return new StaffDashboardViewModel();

            string dept = staff.Department ?? "Unknown";
            var model = new StaffDashboardViewModel
            {
                User = MapUserSession(staff),
                Department = dept
            };

            // Get all clearance records for this department, including student info
            var records = _context.ClearanceRecords
                .Include(c => c.Student)
                .Where(c => c.Department == dept)
                .ToList();

            int pending = records.Count(r => r.Status == "Pending");
            int cleared = records.Count(r => r.Status == "Cleared");
            int rejected = records.Count(r => r.Status == "Rejected");
            int total = records.Count;

            // Recent activity (last 5 updates)
            model.RecentActivity = records
                .OrderByDescending(r => r.LastUpdated)
                .Take(5)
                .Select(r => $"{r.Student.FullName} - {r.Status} ({r.LastUpdated:MMM dd})")
                .ToList();

            model.ClearedToday = records.Count(r => r.Status == "Cleared" && r.LastUpdated.Date == DateTime.Today);

            // ═══ Build department‑specific widgets and table ═══
            switch (dept)
            {
                case "Registrar":
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Clearance", Value = pending.ToString(), Subtitle = "Students", Icon = "📋", Color = "#e67e22" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "This semester", Icon = "✅", Color = "#27ae60" },
                        new DashboardWidget { Title = "Rejected", Value = rejected.ToString(), Subtitle = "Requires document", Icon = "❌", Color = "#e74c3c" },
                        new DashboardWidget { Title = "Total Students", Value = total.ToString(), Subtitle = "Assigned", Icon = "👥", Color = "#0984e3" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Status", "Last Updated" };
                    model.TableData = records.OrderBy(r => r.Student.FullName).Select(r => new object[] { r.StudentId, r.Student.FullName, r.Status, r.LastUpdated.ToString("MMM dd, yyyy") }).ToList();
                    break;

                case "Library":
                    // Count overdue books etc. – we'll simulate with a "Remarks" containing "overdue"
                    int overdue = records.Count(r => r.Remarks != null && r.Remarks.Contains("overdue", StringComparison.OrdinalIgnoreCase));
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Library", Value = pending.ToString(), Subtitle = "Awaiting clearance", Icon = "📚", Color = "#e67e22" },
                        new DashboardWidget { Title = "Overdue Books", Value = overdue.ToString(), Subtitle = "Students", Icon = "⚠️", Color = "#e74c3c" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "This month", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Book Status", "Last Updated" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Remarks ?? "—", r.LastUpdated.ToString("MMM dd, yyyy") }).ToList();
                    break;

                case "Finance":
                    // Assume "Balance" in Remarks
                    int unpaid = records.Count(r => r.Remarks != null && r.Remarks.Contains("Balance"));
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Balances", Value = unpaid.ToString(), Subtitle = "Students", Icon = "💰", Color = "#e67e22" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "Fully paid", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Balance Status", "Last Updated" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Remarks ?? "No balance", r.LastUpdated.ToString("MMM dd, yyyy") }).ToList();
                    break;

                case "Guidance":
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Counseling", Value = pending.ToString(), Subtitle = "Sessions needed", Icon = "🧠", Color = "#8e44ad" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "Completed", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Status", "Notes" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Status, r.Remarks ?? "" }).ToList();
                    break;

                case "Laboratory":
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Lab", Value = pending.ToString(), Subtitle = "Equipment returns", Icon = "🔬", Color = "#e67e22" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "All returned", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Equipment Status", "Last Updated" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Remarks ?? "Pending", r.LastUpdated.ToString("MMM dd, yyyy") }).ToList();
                    break;

                case "Clinic":
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Medical", Value = pending.ToString(), Subtitle = "Health checks", Icon = "🏥", Color = "#e67e22" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "Complete", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Medical Status", "Last Updated" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Status, r.LastUpdated.ToString("MMM dd, yyyy") }).ToList();
                    break;

                case "Dept. Chair":
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Approvals", Value = pending.ToString(), Subtitle = "Final signature", Icon = "✍️", Color = "#e67e22" },
                        new DashboardWidget { Title = "Approved", Value = cleared.ToString(), Subtitle = "Cleared", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Status", "Last Updated" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Status, r.LastUpdated.ToString("MMM dd, yyyy") }).ToList();
                    break;

                case "Student Affairs":
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending Activities", Value = pending.ToString(), Subtitle = "Requirements", Icon = "🎓", Color = "#e67e22" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "All done", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Status", "Remarks" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Status, r.Remarks ?? "" }).ToList();
                    break;

                case "IT Department":
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending IT", Value = pending.ToString(), Subtitle = "Account/equipment", Icon = "💻", Color = "#e67e22" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "Cleared", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Status", "Remarks" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Status, r.Remarks ?? "" }).ToList();
                    break;

                default:
                    // Fallback generic widget
                    model.Widgets = new List<DashboardWidget>
                    {
                        new DashboardWidget { Title = "Pending", Value = pending.ToString(), Subtitle = "", Icon = "📋", Color = "#e67e22" },
                        new DashboardWidget { Title = "Cleared", Value = cleared.ToString(), Subtitle = "", Icon = "✅", Color = "#27ae60" }
                    };
                    model.TableHeaders = new List<string> { "Student ID", "Name", "Status" };
                    model.TableData = records.Select(r => new object[] { r.StudentId, r.Student.FullName, r.Status }).ToList();
                    break;
            }

            return model;
        }

        public ManageStudentsViewModel GetManageStudents(string staffId, string? search, string? filterStatus)
        {
            var staff = _context.Users.Find(staffId);
            var dept = staff?.Department ?? "";

            var studentIdsQuery = _context.ClearanceRecords
                .Where(c => c.Department == dept)
                .Select(c => c.StudentId)
                .Distinct();

            var students = _context.Users
                .Where(u => studentIdsQuery.Contains(u.UserId))
                .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                students = students
                    .Where(s => s.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) || s.UserId.Contains(search))
                    .ToList();
            }

            var studentRecords = new List<StudentRecord>();

            foreach (var s in students)
            {
                var clearance = _context.ClearanceRecords
                    .FirstOrDefault(c => c.StudentId == s.UserId && c.Department == dept);

                if (!string.IsNullOrWhiteSpace(filterStatus) && (clearance == null || clearance.Status != filterStatus))
                    continue;

                studentRecords.Add(new StudentRecord
                {
                    StudentId = s.UserId,
                    Name = s.FullName,
                    CourseYear = s.Course ?? "",
                    Status = clearance?.Status ?? "Pending",
                    LastUpdated = clearance?.LastUpdated.ToString("MMM dd, yyyy") ?? ""
                });
            }

            return new ManageStudentsViewModel
            {
                User = MapUserSession(staff),
                Students = studentRecords,
                SearchQuery = search ?? "",
                FilterStatus = filterStatus ?? ""
            };
        }

        public void UpdateStudentStatus(string studentId, string newStatus, string remarks, string staffId)
        {
            var staff = _context.Users.Find(staffId);
            var dept = staff?.Department ?? "";

            var record = _context.ClearanceRecords
                .FirstOrDefault(c => c.StudentId == studentId && c.Department == dept);

            if (record != null)
            {
                record.Status = newStatus;
                record.Remarks = remarks;
                record.LastUpdated = DateTime.UtcNow;
                _context.SaveChanges();

                // Notification
                _context.Notifications.Add(new Notification
                {
                    UserId = studentId,
                    Message = $"{dept} clearance updated to {newStatus}: {remarks}",
                    CreatedAt = DateTime.UtcNow
                });

                // Audit log
                _logService.Log("Staff updated clearance",
                    actorUserId: staffId,
                    actorName: staff.FullName,
                    actorRole: "staff",
                    affectedUserId: studentId,
                    affectedUserName: _context.Users.Find(studentId)?.FullName,
                    details: $"Department: {dept}, New status: {newStatus}, Remarks: {remarks}");

                _context.SaveChanges();
            }
        }

        public ReportsViewModel GetReports(string staffId)
        {
            var staff = _context.Users.Find(staffId);
            var dept = staff?.Department ?? "";

            var records = _context.ClearanceRecords.Where(c => c.Department == dept).ToList();
            int cleared = records.Count(r => r.Status == "Cleared");
            int pending = records.Count(r => r.Status == "Pending");
            int total = records.Count;
            int completionRate = total > 0 ? (cleared * 100 / total) : 0;

            var departmentReports = records.GroupBy(r => r.Department)
                .Select(g => new DepartmentReport
                {
                    Department = g.Key,
                    ClearedCount = g.Count(r => r.Status == "Cleared"),
                    PendingCount = g.Count(r => r.Status == "Pending"),
                    AvgClearanceDays = $"{g.Average(r => (DateTime.UtcNow - r.LastUpdated).TotalDays):F1}"
                }).ToList();

            return new ReportsViewModel
            {
                User = MapUserSession(staff),
                ClearedStudents = cleared,
                PendingClearance = pending,
                CompletionRate = completionRate,
                CompletionTarget = "90%",
                DepartmentReports = departmentReports
            };
        }

        public StaffSettingsViewModel GetSettings(string staffId)
        {
            var staff = _context.Users.Find(staffId);
            if (staff == null) return new StaffSettingsViewModel();

            string[] parts = staff.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string first = parts.Length > 0 ? parts[0] : "";
            string last = parts.Length > 1 ? parts[^1] : "";
            string middle = parts.Length > 2 ? string.Join(" ", parts[1..^1]) : "";

            return new StaffSettingsViewModel
            {
                User = MapUserSession(staff),
                FirstName = first,
                MiddleName = middle,
                LastName = last,
                Email = $"{staff.UserId?.ToLower()}@university.edu",
                Department = staff.Department ?? "",
                NotifyOnCleared = true,
                DailySummary = true,
                SmsAlerts = false
            };
        }

        public void SaveSettings(StaffSettingsViewModel model)
        {
            var staff = _context.Users.Find(model.User.StudentId);
            if (staff == null) throw new Exception("Staff not found.");

            string fullName = $"{model.FirstName} {model.MiddleName} {model.LastName}".Trim();
            while (fullName.Contains("  ")) fullName = fullName.Replace("  ", " ");
            staff.FullName = fullName;

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                if (string.IsNullOrEmpty(model.CurrentPassword) || !BCrypt.Net.BCrypt.Verify(model.CurrentPassword, staff.PasswordHash))
                    throw new Exception("Current password is incorrect.");
                if (model.NewPassword != model.ConfirmNewPassword)
                    throw new Exception("New passwords do not match.");
                staff.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            }

            _context.SaveChanges();
        }

        public void UpdateProfilePicture(string userId, string fileName)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.ProfilePicture = fileName;
                _context.SaveChanges();
            }
        }

        public UpdateStatusViewModel? GetUpdateStatusViewModel(string studentId, string staffId)
        {
            var student = _context.Users.Find(studentId);
            if (student == null) return null;
            return new UpdateStatusViewModel { StudentId = studentId, NewStatus = "Cleared", Remarks = "" };
        }

        private UserSession MapUserSession(User? user)
        {
            if (user == null) return new UserSession();
            return new UserSession
            {
                UserId = user.UserId.GetHashCode(),
                FullName = user.FullName,
                Role = user.Role,
                StudentId = user.UserId,
                Course = user.Course ?? "",
                Department = user.Department ?? "",
                ProfilePicture = user.ProfilePicture
            };
        }
    }
}