using System;
using System.Linq;
using BusStation.Core.Data;
using BusStation.Core.Models;

namespace BusStation.Core.Services
{
    public class TicketService
    {
        private readonly BusStationDbContext _context;

        public TicketService(BusStationDbContext context)
        {
            _context = context;
        }

        public TicketResult BuyTicket(Guid userId, Guid tripId,
            Guid fromStopId, Guid toStopId)
        {
            var trip = _context.Trips.FirstOrDefault(t => t.TripId == tripId);
            if (trip == null)
                return new TicketResult
                    { IsSuccess = false, ErrorMessage = "Trip not found." };

            if (trip.AvailableSeats <= 0)
                return new TicketResult
                    { IsSuccess = false, ErrorMessage = "No available seats." };

            var routeStops = _context.RouteStops
                .Where(rs => rs.RouteId == trip.RouteId)
                .OrderBy(rs => rs.OrderIndex)
                .ToList();

            var fromIdx = routeStops.FindIndex(rs => rs.StopId == fromStopId);
            var toIdx = routeStops.FindIndex(rs => rs.StopId == toStopId);

            if (fromIdx < 0 || toIdx < 0 || fromIdx >= toIdx)
                return new TicketResult
                    { IsSuccess = false, ErrorMessage = "Invalid stops." };

            var distance = routeStops
                .Skip(fromIdx + 1).Take(toIdx - fromIdx)
                .Sum(rs => rs.DistanceFromPrevKm);

            var price = distance * trip.PricePerKm;

            var ticket = new Ticket
            {
                TicketId = Guid.NewGuid(),
                UserId = userId,
                TripId = tripId,
                FromStopId = fromStopId,
                ToStopId = toStopId,
                Price = price,
                PurchaseDate = DateTime.UtcNow,
                IsPaid = false
            };

            trip.AvailableSeats--;
            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return new TicketResult
                { IsSuccess = true, TicketId = ticket.TicketId, Price = price };
        }
    }
}