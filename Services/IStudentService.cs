using System.Collections.Generic;
using ClearStep.Models;

namespace ClearStep.Services
{
    public interface IStudentService
    {
        StudentDashboardViewModel GetDashboard(string studentId);
        MyClearanceViewModel GetMyClearance(string studentId);
        NotificationsViewModel GetNotifications(string studentId);
        StudentSettingsViewModel GetSettings(string studentId);
        void SaveSettings(StudentSettingsViewModel model);
        void UpdateProfilePicture(string userId, string fileName);
    }
}