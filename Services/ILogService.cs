using System.Collections.Generic;
using ClearStep.Models.Entities;

namespace ClearStep.Services
{
    public interface ILogService
    {
        void Log(string action, string? actorUserId = null, string? actorName = null, string? actorRole = null,
                 string? affectedUserId = null, string? affectedUserName = null, string? details = null);
        List<AuditLog> GetRecentLogs(int count = 50);
        List<AuditLog> GetAllLogs();
    }
}