using System;
using System.Collections.Generic;
using System.Linq;
using ClearStep.Data;
using ClearStep.Models.Entities;

namespace ClearStep.Services
{
    public class LogService : ILogService
    {
        private readonly ClearStepDbContext _context;

        public LogService(ClearStepDbContext context)
        {
            _context = context;
        }

        public void Log(string action, string? actorUserId = null, string? actorName = null, string? actorRole = null,
                        string? affectedUserId = null, string? affectedUserName = null, string? details = null)
        {
            var log = new AuditLog
            {
                Action = action,
                ActorUserId = actorUserId,
                ActorName = actorName,
                ActorRole = actorRole,
                AffectedUserId = affectedUserId,
                AffectedUserName = affectedUserName,
                Details = details,
                Timestamp = DateTime.UtcNow
            };
            _context.AuditLogs.Add(log);
            _context.SaveChanges();
        }

        public List<AuditLog> GetRecentLogs(int count = 50)
        {
            return _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(count)
                .ToList();
        }

        public List<AuditLog> GetAllLogs()
        {
            return _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }
    }
}