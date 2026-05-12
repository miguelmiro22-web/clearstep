using System;
using System.ComponentModel.DataAnnotations;

namespace ClearStep.Models.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Action { get; set; } = string.Empty;         // e.g. "Added staff"
        [MaxLength(50)]
        public string? ActorUserId { get; set; }                  // who performed the action
        [MaxLength(100)]
        public string? ActorName { get; set; }
        [MaxLength(50)]
        public string? ActorRole { get; set; }
        [MaxLength(50)]
        public string? AffectedUserId { get; set; }               // target student/staff ID
        [MaxLength(100)]
        public string? AffectedUserName { get; set; }
        [MaxLength(450)]
        public string? Details { get; set; }                      // additional info
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}