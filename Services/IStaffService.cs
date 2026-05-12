using System.Collections.Generic;
using ClearStep.Models;

namespace ClearStep.Services
{
    public interface IStaffService
    {
        StaffDashboardViewModel GetDashboard(string staffId);
        ManageStudentsViewModel GetManageStudents(string staffId, string? search, string? filterStatus);
        UpdateStatusViewModel? GetUpdateStatusViewModel(string studentId, string staffId);
        void UpdateStudentStatus(string studentId, string newStatus, string remarks, string staffId);
        ReportsViewModel GetReports(string staffId);
        StaffSettingsViewModel GetSettings(string staffId);
        void SaveSettings(StaffSettingsViewModel model);
        void UpdateProfilePicture(string userId, string fileName);
    }
}