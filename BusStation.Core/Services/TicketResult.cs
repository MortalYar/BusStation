using System;

namespace BusStation.Core.Services
{
    public class TicketResult
    {
        public bool IsSuccess { get; set; }
        public Guid? TicketId { get; set; }
        public decimal Price { get; set; }
        public string? ErrorMessage { get; set; }
    }
}