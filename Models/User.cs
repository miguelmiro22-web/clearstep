using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClearStep.Models.Entities
{
    public class User
    {
        [Key]
        public string UserId { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Role { get; set; } = string.Empty;      // "student", "staff", "admin"

        [MaxLength(50)]
        public string? Course { get; set; }

        [MaxLength(50)]
        public string? Department { get; set; }

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? ProfilePicture { get; set; }

        public ICollection<ClearanceRecord> ClearanceRecords { get; set; } = new List<ClearanceRecord>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}