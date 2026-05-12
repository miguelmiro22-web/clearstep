using System.Linq;
using ClearStep.Data;
using ClearStep.Models;
using ClearStep.Models.Entities;

namespace ClearStep.Services
{
    public class AuthService : IAuthService
    {
        private readonly ClearStepDbContext _context;

        public AuthService(ClearStepDbContext context)
        {
            _context = context;
        }

        public UserSession? Login(string userId, string password, string role)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId && u.Role == role);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;

            return MapToSession(user);
        }

        public User? GetUserById(string userId)
        {
            return _context.Users.Find(userId);
        }

        private UserSession MapToSession(User user)
        {
            return new UserSession
            {
                UserId = user.UserId.GetHashCode(), // or use int.Parse if you change type – keep as string in DB; here we use a dummy int
                FullName = user.FullName,
                Role = user.Role,
                StudentId = user.UserId,
                Course = user.Course ?? "",
                Department = user.Department ?? ""
            };
        }
    }
}