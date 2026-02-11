using System;
using System.ComponentModel.DataAnnotations;

namespace BusStation.Core.Models
{
    public class Trip
    {
        [Key]
        public Guid TripId { get; set; }
        public Guid RouteId { get; set; }
        public DateTime DepartureTime { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public decimal PricePerKm { get; set; }

        public Route Route { get; set; }
    }
}