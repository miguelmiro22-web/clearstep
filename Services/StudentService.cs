using System;
using System.Collections.Generic;
using System.Linq;
using ClearStep.Data;
using ClearStep.Models;
using ClearStep.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClearStep.Services
{
    public class StudentService : IStudentService
    {
        private readonly ClearStepDbContext _context;

        public StudentService(ClearStepDbContext context)
        {
            _context = context;
        }

        public StudentDashboardViewModel GetDashboard(string studentId)
        {
            var user = _context.Users.Find(studentId);
            var records = _context.ClearanceRecords.Where(c => c.StudentId == studentId).ToList();
            int total = records.Count;
            int cleared = records.Count(r => r.Status == "Cleared");
            int pending = records.Count(r => r.Status == "Pending");

            return new StudentDashboardViewModel
            {
                User = MapUserSession(user),
                AcademicYear = "AY 2025–2026 · Semester 2",
                TotalDepartments = total,
                Cleared = cleared,
                Pending = pending,
                Clearances = records.Select(MapClearanceRecord).ToList()
            };
        }

        public MyClearanceViewModel GetMyClearance(string studentId)
        {
            var user = _context.Users.Find(studentId);
            var records = _context.ClearanceRecords.Where(c => c.StudentId == studentId).ToList();
            string nextSteps = records.Any(r => r.Status == "Pending")
                ? "Complete pending clearances: " + string.Join(", ", records.Where(r => r.Status == "Pending").Select(r => r.Department))
                : "All departments cleared – you are ready for graduation!";

            return new MyClearanceViewModel
            {
                User = MapUserSession(user),
                Clearances = records.Select(MapClearanceRecord).ToList(),
                NextSteps = nextSteps
            };
        }

        public NotificationsViewModel GetNotifications(string studentId)
        {
            var user = _context.Users.Find(studentId);
            var notifs = _context.Notifications
                .Where(n => n.UserId == studentId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            return new NotificationsViewModel
            {
                User = MapUserSession(user),
                Notifications = notifs.Select(n => new NotificationItem
                {
                    Title = n.Message,
                    Description = "",
                    Icon = n.IsRead ? "✅" : "📌",
                    TimeAgo = GetTimeAgo(n.CreatedAt)
                }).ToList()
            };
        }

        public StudentSettingsViewModel GetSettings(string studentId)
        {
            var user = _context.Users.Find(studentId);
            if (user == null) return new StudentSettingsViewModel();

            string[] parts = user.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string first = parts.Length > 0 ? parts[0] : "";
            string last = parts.Length > 1 ? parts[^1] : "";
            string middle = parts.Length > 2 ? string.Join(" ", parts[1..^1]) : "";

            return new StudentSettingsViewModel
            {
                User = MapUserSession(user),
                FirstName = first,
                MiddleName = middle,
                LastName = last,
                Email = $"{user.UserId.ToLower()}@university.edu"
            };
        }

        public void SaveSettings(StudentSettingsViewModel model)
        {
            var user = _context.Users.Find(model.User.StudentId);
            if (user == null) throw new Exception("Student not found.");

            string fullName = $"{model.FirstName} {model.MiddleName} {model.LastName}".Trim();
            while (fullName.Contains("  ")) fullName = fullName.Replace("  ", " ");
            user.FullName = fullName;

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                if (string.IsNullOrEmpty(model.CurrentPassword) || !BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
                    throw new Exception("Current password is incorrect.");
                if (model.NewPassword != model.ConfirmNewPassword)
                    throw new Exception("New passwords do not match.");
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            }

            _context.SaveChanges();
            model.User.FullName = fullName;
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

        private ClearanceRecordViewModel MapClearanceRecord(Models.Entities.ClearanceRecord c)
        {
            return new ClearanceRecordViewModel
            {
                Id = c.Id,
                Department = c.Department,
                StaffInCharge = c.StaffInCharge,
                Status = c.Status,
                Remarks = c.Remarks ?? "",
                LastUpdated = c.LastUpdated
            };
        }

        private string GetTimeAgo(DateTime dt)
        {
            var span = DateTime.UtcNow - dt;
            if (span.TotalMinutes < 1) return "just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            return $"{(int)span.TotalDays}d ago";
        }
    }
}