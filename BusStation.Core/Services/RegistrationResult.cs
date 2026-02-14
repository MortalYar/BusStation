using System;

namespace BusStation.Core.Services
{
    public class RegistrationResult
    {
        public bool IsSuccess { get; set; }
        public Guid? UserId { get; set; }
        public string ErrorMessage { get; set; }
    }
}