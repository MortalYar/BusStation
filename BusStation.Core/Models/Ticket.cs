using System;
using System.ComponentModel.DataAnnotations;

namespace BusStation.Core.Models
{
    public class Ticket
    {
        [Key]
        public Guid TicketId { get; set; }
        public Guid UserId { get; set; }
        public Guid TripId { get; set; }
        public Guid FromStopId { get; set; }
        public Guid ToStopId { get; set; }
        public decimal Price { get; set; }
        public DateTime PurchaseDate { get; set; }
        public bool IsPaid { get; set; }

        public User User { get; set; }
        public Trip Trip { get; set; }
        public Stop FromStop { get; set; }
        public Stop ToStop { get; set; }
    }
}