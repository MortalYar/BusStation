using NUnit.Framework;
using System;
using BusStation.Core.Data;
using BusStation.Core.Models;
using BusStation.Core.Services;

namespace BusStation.Tests
{
    [TestFixture]
    public class RouteFinderTests
    {
        private BusStationDbContext _context;
        private RouteFinderService _routeFinder;

        [SetUp]
        public void Setup()
        {
            _context = TestDbContextFactory.CreateInMemory();
            _routeFinder = new RouteFinderService(_context);

            var stopMoscow = new Stop { StopId = Guid.NewGuid(), Name = "Москва" };
            var stopTver = new Stop { StopId = Guid.NewGuid(), Name = "Тверь" };
            var stopNovgorod = new Stop { StopId = Guid.NewGuid(), Name = "Великий Новгород" };
            var stopSpb = new Stop { StopId = Guid.NewGuid(), Name = "Санкт-Петербург" };

            _context.Stops.AddRange(stopMoscow, stopTver, stopNovgorod, stopSpb);

            var route1 = new Route { RouteId = Guid.NewGuid(), Name = "Москва - Новгород" };
            var route2 = new Route { RouteId = Guid.NewGuid(), Name = "Новгород - СПб" };
            _context.Routes.AddRange(route1, route2);

            _context.RouteStops.AddRange(
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route1.RouteId,
                    StopId = stopMoscow.StopId, OrderIndex = 0,
                    DistanceFromPrevKm = 0, TimeFromPrevMinutes = 0
                },
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route1.RouteId,
                    StopId = stopTver.StopId, OrderIndex = 1,
                    DistanceFromPrevKm = 180, TimeFromPrevMinutes = 150
                },
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route1.RouteId,
                    StopId = stopNovgorod.StopId, OrderIndex = 2,
                    DistanceFromPrevKm = 360, TimeFromPrevMinutes = 300
                }
            );

            _context.RouteStops.AddRange(
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route2.RouteId,
                    StopId = stopNovgorod.StopId, OrderIndex = 0,
                    DistanceFromPrevKm = 0, TimeFromPrevMinutes = 0
                },
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route2.RouteId,
                    StopId = stopSpb.StopId, OrderIndex = 1,
                    DistanceFromPrevKm = 190, TimeFromPrevMinutes = 180
                }
            );

            _context.Trips.Add(new Trip
            {
                TripId = Guid.NewGuid(), RouteId = route1.RouteId,
                DepartureTime = DateTime.UtcNow.AddDays(1),
                TotalSeats = 45, AvailableSeats = 10, PricePerKm = 4m
            });
            _context.Trips.Add(new Trip
            {
                TripId = Guid.NewGuid(), RouteId = route2.RouteId,
                DepartureTime = DateTime.UtcNow.AddDays(1),
                TotalSeats = 45, AvailableSeats = 10, PricePerKm = 5m
            });

            _context.SaveChanges();
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void FindRoute_DirectRoute_ShouldReturnOneLeg()
        {
            var plan = _routeFinder.FindRoute("Москва", "Тверь");

            Assert.That(plan, Is.Not.Null);
            Assert.That(plan!.Legs.Count, Is.EqualTo(1));
            Assert.That(plan.TotalDistanceKm, Is.EqualTo(180));
        }

        [Test]
        public void FindRoute_WithTransfer_ShouldReturnTwoLegs()
        {
            var plan = _routeFinder.FindRoute("Москва", "Санкт-Петербург");

            Assert.That(plan, Is.Not.Null);
            Assert.That(plan!.Legs.Count, Is.EqualTo(2));
            Assert.That(plan.TotalDistanceKm, Is.EqualTo(180 + 360 + 190));
        }

        [Test]
        public void FindRoute_WithTransfer_ShouldCalculateTotalTime()
        {
            var plan = _routeFinder.FindRoute("Москва", "Санкт-Петербург");

            Assert.That(plan, Is.Not.Null);
            Assert.That(plan!.TotalTimeMinutes, Is.EqualTo(150 + 300 + 180));
        }

        [Test]
        public void FindRoute_WithTransfer_ShouldCalculateTotalPrice()
        {
            var plan = _routeFinder.FindRoute("Москва", "Санкт-Петербург");

            Assert.That(plan, Is.Not.Null);
            Assert.That(plan!.TotalPrice, Is.EqualTo(2160m + 950m));
        }

        [Test]
        public void FindRoute_Impossible_ShouldReturnNull()
        {
            var plan = _routeFinder.FindRoute("Санкт-Петербург", "Москва");

            Assert.That(plan, Is.Null);
        }

        [Test]
        public void FindRoute_UnknownStop_ShouldReturnNull()
        {
            var plan = _routeFinder.FindRoute("Москва", "Владивосток");

            Assert.That(plan, Is.Null);
        }
    }
}