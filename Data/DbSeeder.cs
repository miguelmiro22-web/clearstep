using Microsoft.EntityFrameworkCore;
using ClearStep.Models.Entities;

namespace ClearStep.Data
{
    public static class DbSeeder
    {
        public static void Seed(ClearStepDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Users.Any()) return;

            var admin = new User
            {
                UserId = "admin",
                FullName = "Administrator",
                Role = "admin",
                Course = "",
                Department = "",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
            };

            context.Users.Add(admin);
            context.SaveChanges();
        }
    }
}