using System;
using System.Security.Cryptography;
using System.Text;
using BusStation.Core.Models;
using BusStation.Core.Repositories;

namespace BusStation.Core.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public RegistrationResult Register(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Login))
                return new RegistrationResult
                    { IsSuccess = false, ErrorMessage = "Login is required." };

            if (string.IsNullOrEmpty(user.PasswordHash) || user.PasswordHash.Length < 8)
                return new RegistrationResult
                    { IsSuccess = false, ErrorMessage = "Password must be at least 8 characters long." };

            if (_userRepository.GetByLogin(user.Login) != null)
                return new RegistrationResult
                    { IsSuccess = false, ErrorMessage = "Login already exists." };

            user.UserId = Guid.NewGuid();
            user.PasswordHash = HashPassword(user.PasswordHash);
            _userRepository.Add(user);

            return new RegistrationResult { IsSuccess = true, UserId = user.UserId };
        }

        public User Authenticate(string login, string password)
        {
            var user = _userRepository.GetByLogin(login);
            if (user == null) return null;
            if (user.PasswordHash != HashPassword(password)) return null;
            return user;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}