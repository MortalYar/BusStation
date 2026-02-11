using System;
using System.ComponentModel.DataAnnotations;

namespace BusStation.Core.Models
{
    public enum UserRole
    {
        Passenger,
        Administrator
    }

    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string? MiddleName { get; set; }

        [Required]
        public string Login { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public UserRole Role { get; set; } = UserRole.Passenger;
        
    }
}