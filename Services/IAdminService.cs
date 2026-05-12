using System.Collections.Generic;
using ClearStep.Models;

namespace ClearStep.Services
{
    public interface IAdminService
    {
        AdminDashboardViewModel GetDashboard();
        List<StaffViewModel> GetAllStaff();
        void AddStaff(StaffViewModel model);
        void RemoveStaff(string staffId);
        StaffEditViewModel? GetStaffForEdit(string staffId);
        void UpdateStaff(StaffEditViewModel model);

        List<StudentRecord> GetAllStudents();
        void AddStudent(string studentId, string firstName, string? middleName, string lastName, string course, string year);
        void RemoveStudent(string studentId);
        StudentEditViewModel? GetStudentForEdit(string studentId);
        void UpdateStudent(StudentEditViewModel model);

        List<LogEntry> GetLogs();
        void PerformMaintenance();
    }
}