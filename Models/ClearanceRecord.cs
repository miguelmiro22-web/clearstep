using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClearStep.Models.Entities
{
    public class ClearanceRecord
    {
        public int Id { get; set; }

        [ForeignKey(nameof(Student))]
        [Required]
        public string StudentId { get; set; } = string.Empty;
        public User Student { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [MaxLength(100)]
        public string StaffInCharge { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pending";  // "Cleared", "Pending", "Rejected"

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}