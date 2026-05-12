using System;
using System.Collections.Generic;

namespace ClearStep.Models
{
    public class UserSession
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string? ProfilePicture { get; set; }
    }

    public class LoginViewModel
    {
        public string Role { get; set; } = "student";
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
    }

    public class ClearanceRecordViewModel
    {
        public int Id { get; set; }
        public string Department { get; set; } = string.Empty;
        public string StaffInCharge { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }
    }

    public class StudentDashboardViewModel
    {
        public UserSession User { get; set; } = new();
        public string AcademicYear { get; set; } = "AY 2025–2026 · Semester 2";
        public int TotalDepartments { get; set; }
        public int Cleared { get; set; }
        public int Pending { get; set; }
        public int ProgressPercent => TotalDepartments > 0 ? (Cleared * 100 / TotalDepartments) : 0;
        public List<ClearanceRecordViewModel> Clearances { get; set; } = new();
    }

    public class MyClearanceViewModel
    {
        public UserSession User { get; set; } = new();
        public List<ClearanceRecordViewModel> Clearances { get; set; } = new();
        public string NextSteps { get; set; } = string.Empty;
    }

    public class NotificationItem
    {
        public string Icon { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class NotificationsViewModel
    {
        public UserSession User { get; set; } = new();
        public List<NotificationItem> Notifications { get; set; } = new();
    }

    public class StudentRecord
    {
        public string StudentId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string CourseYear { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string LastUpdated { get; set; } = string.Empty;
    }

    public class DashboardWidget
    {
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Icon { get; set; } = "📊";
        public string Color { get; set; } = "#0984e3"; // background color for the card left border
    }

    public class StaffDashboardViewModel
    {
        public UserSession User { get; set; } = new();
        public string Department { get; set; } = string.Empty;
        public List<DashboardWidget> Widgets { get; set; } = new();
        public List<object[]> TableData { get; set; } = new();   // each row is object[] with columns
        public List<string> TableHeaders { get; set; } = new();
        public List<string> RecentActivity { get; set; } = new();
        public int ClearedToday { get; set; }
    }

    public class ManageStudentsViewModel
    {
        public UserSession User { get; set; } = new();
        public List<StudentRecord> Students { get; set; } = new();
        public string SearchQuery { get; set; } = string.Empty;
        public string FilterStatus { get; set; } = string.Empty;
        public string? SuccessMessage { get; set; }
    }

    public class UpdateStatusViewModel
    {
        public string StudentId { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }

    public class ReportsViewModel
    {
        public UserSession User { get; set; } = new();
        public int ClearedStudents { get; set; }
        public int PendingClearance { get; set; }
        public int CompletionRate { get; set; }
        public string CompletionTarget { get; set; } = string.Empty;
        public List<DepartmentReport> DepartmentReports { get; set; } = new();
    }

    public class DepartmentReport
    {
        public string Department { get; set; } = string.Empty;
        public int ClearedCount { get; set; }
        public int PendingCount { get; set; }
        public string AvgClearanceDays { get; set; } = string.Empty;
    }

    public class StaffSettingsViewModel
    {
        public UserSession User { get; set; } = new();
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public bool NotifyOnCleared { get; set; } = true;
        public bool DailySummary { get; set; } = true;
        public bool SmsAlerts { get; set; } = false;
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmNewPassword { get; set; }
        public string? SuccessMessage { get; set; }
    }

    public class StudentSettingsViewModel
    {
        public UserSession User { get; set; } = new();
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmNewPassword { get; set; }
        public string? SuccessMessage { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalStaff { get; set; }
        public int ClearedStudents { get; set; }
    }

    public class StaffViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public List<string>? DepartmentOptions { get; set; }
    }

    public class StaffManageViewModel
    {
        public List<StaffViewModel> StaffList { get; set; } = new();
        public string SuggestedStaffId { get; set; } = string.Empty;
        public List<string> DepartmentOptions { get; set; } = new();
    }

    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public string Action { get; set; } = string.Empty;
    }

    public class ManageStudentsAdminViewModel
    {
        public List<StudentRecord> Students { get; set; } = new();
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Course { get; set; }
        public string? Year { get; set; }
        public string? StudentId { get; set; }
        public string SuggestedStudentId { get; set; } = string.Empty;
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
        public List<string> CourseOptions { get; set; } = new();
        public List<string> YearOptions { get; set; } = new();
    }

    public class StaffEditViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public List<string> DepartmentOptions { get; set; } = new();
    }

    public class StudentEditViewModel
    {
        public string StudentId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public List<string> CourseOptions { get; set; } = new();
        public List<string> YearOptions { get; set; } = new();
    }
}