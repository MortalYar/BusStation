using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BusStation.Core.Data;

namespace BusStation.Core.Services
{
    public class RoutePlan
    {
        public List<RoutePlanLeg> Legs { get; set; } = new();
        public int TotalDistanceKm => Legs.Sum(l => l.DistanceKm);
        public int TotalTimeMinutes => Legs.Sum(l => l.TimeMinutes);
        public decimal TotalPrice => Legs.Sum(l => l.Price);
    }

    public class RoutePlanLeg
    {
        public Guid TripId { get; set; }
        public string FromStop { get; set; }
        public string ToStop { get; set; }
        public int DistanceKm { get; set; }
        public int TimeMinutes { get; set; }
        public decimal Price { get; set; }
    }

    public class RouteFinderService
    {
        private readonly BusStationDbContext _context;

        public RouteFinderService(BusStationDbContext context)
        {
            _context = context;
        }

        public RoutePlan FindRoute(string fromStopName, string toStopName)
        {
            var trips = _context.Trips
                .Include(t => t.Route)
                    .ThenInclude(r => r.Stops)
                        .ThenInclude(rs => rs.Stop)
                .Where(t => t.AvailableSeats > 0)
                .ToList();

            var visited = new HashSet<string>();
            var queue = new Queue<(string current, List<RoutePlanLeg> legs)>();
            queue.Enqueue((fromStopName, new List<RoutePlanLeg>()));
            visited.Add(fromStopName);

            while (queue.Count > 0)
            {
                var (current, legs) = queue.Dequeue();
                if (current == toStopName && legs.Count > 0)
                    return new RoutePlan { Legs = legs };

                foreach (var trip in trips)
                {
                    var stops = trip.Route.Stops
                        .OrderBy(s => s.OrderIndex).ToList();
                    var curIdx = stops
                        .FindIndex(s => s.Stop.Name == current);
                    if (curIdx < 0) continue;

                    for (int i = curIdx + 1; i < stops.Count; i++)
                    {
                        var nextStop = stops[i].Stop.Name;
                        if (visited.Contains(nextStop)) continue;

                        var dist = stops.Skip(curIdx + 1).Take(i - curIdx)
                            .Sum(s => s.DistanceFromPrevKm);
                        var time = stops.Skip(curIdx + 1).Take(i - curIdx)
                            .Sum(s => s.TimeFromPrevMinutes);

                        var newLegs = new List<RoutePlanLeg>(legs)
                        {
                            new RoutePlanLeg
                            {
                                TripId = trip.TripId,
                                FromStop = current,
                                ToStop = nextStop,
                                DistanceKm = dist,
                                TimeMinutes = time,
                                Price = dist * trip.PricePerKm
                            }
                        };

                        if (nextStop == toStopName)
                            return new RoutePlan { Legs = newLegs };

                        visited.Add(nextStop);
                        queue.Enqueue((nextStop, newLegs));
                    }
                }
            }

            return null;
        }
    }
}