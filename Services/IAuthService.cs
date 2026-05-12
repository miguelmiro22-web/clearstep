using ClearStep.Models;
using ClearStep.Models.Entities;

namespace ClearStep.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Authenticates user and returns a UserSession if successful, otherwise null.
        /// </summary>
        UserSession? Login(string userId, string password, string role);
        User? GetUserById(string userId);
    }
}