using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusStation.Core.Models
{
    public class Route
    {
        [Key]
        public Guid RouteId { get; set; }

        [Required]
        public string Name { get; set; }

        public List<RouteStop> Stops { get; set; } = new();
    }

    public class RouteStop
    {
        [Key]
        public Guid RouteStopId { get; set; }
        public Guid RouteId { get; set; }
        public Guid StopId { get; set; }
        public int OrderIndex { get; set; }
        public int DistanceFromPrevKm { get; set; }
        public int TimeFromPrevMinutes { get; set; }

        public Route Route { get; set; }
        public Stop Stop { get; set; }
    }
}