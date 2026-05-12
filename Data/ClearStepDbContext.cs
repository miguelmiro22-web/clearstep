using Microsoft.EntityFrameworkCore;
using ClearStep.Models.Entities;

namespace ClearStep.Data
{
    public class ClearStepDbContext : DbContext
    {
        public ClearStepDbContext(DbContextOptions<ClearStepDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<ClearanceRecord> ClearanceRecords => Set<ClearanceRecord>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasMany(u => u.ClearanceRecords)
                .WithOne(c => c.Student)
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Notifications)
                .WithOne(n => n.User)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserId)
                .IsUnique();
        }
    }
}