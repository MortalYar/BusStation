using NUnit.Framework;
using System;
using System.Linq;
using BusStation.Core.Data;
using BusStation.Core.Models;
using BusStation.Core.Services;

namespace BusStation.Tests
{
    [TestFixture]
    public class TicketServiceTests
    {
        private BusStationDbContext _context;
        private TicketService _ticketService;
        private Guid _tripId, _stopAId, _stopBId, _stopCId, _userId;

        [SetUp]
        public void Setup()
        {
            _context = TestDbContextFactory.CreateInMemory();
            _ticketService = new TicketService(_context);

            var stopA = new Stop { StopId = Guid.NewGuid(), Name = "Москва" };
            var stopB = new Stop { StopId = Guid.NewGuid(), Name = "Тверь" };
            var stopC = new Stop { StopId = Guid.NewGuid(), Name = "Санкт-Петербург" };
            _stopAId = stopA.StopId;
            _stopBId = stopB.StopId;
            _stopCId = stopC.StopId;

            var route = new Route { RouteId = Guid.NewGuid(), Name = "Москва - СПб" };
            _context.Stops.AddRange(stopA, stopB, stopC);
            _context.Routes.Add(route);

            _context.RouteStops.AddRange(
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route.RouteId,
                    StopId = stopA.StopId, OrderIndex = 0,
                    DistanceFromPrevKm = 0, TimeFromPrevMinutes = 0
                },
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route.RouteId,
                    StopId = stopB.StopId, OrderIndex = 1,
                    DistanceFromPrevKm = 180, TimeFromPrevMinutes = 150
                },
                new RouteStop
                {
                    RouteStopId = Guid.NewGuid(), RouteId = route.RouteId,
                    StopId = stopC.StopId, OrderIndex = 2,
                    DistanceFromPrevKm = 500, TimeFromPrevMinutes = 420
                }
            );

            var trip = new Trip
            {
                TripId = Guid.NewGuid(), RouteId = route.RouteId,
                DepartureTime = DateTime.UtcNow.AddDays(1),
                TotalSeats = 45, AvailableSeats = 2, PricePerKm = 5m
            };
            _tripId = trip.TripId;
            _context.Trips.Add(trip);

            var user = new User
            {
                UserId = Guid.NewGuid(), FirstName = "Тест",
                LastName = "Тестов", Login = "test",
                PasswordHash = "hash12345678"
            };
            _userId = user.UserId;
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void BuyTicket_WithValidData_ShouldSucceed()
        {
            var result = _ticketService.BuyTicket(
                _userId, _tripId, _stopAId, _stopBId);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Price, Is.EqualTo(180 * 5m));
        }

        [Test]
        public void BuyTicket_ShouldDecrementAvailableSeats()
        {
            _ticketService.BuyTicket(_userId, _tripId, _stopAId, _stopBId);

            var trip = _context.Trips.First(t => t.TripId == _tripId);
            Assert.That(trip.AvailableSeats, Is.EqualTo(1));
        }

        [Test]
        public void BuyTicket_WhenNoSeats_ShouldFail()
        {
            _ticketService.BuyTicket(_userId, _tripId, _stopAId, _stopBId);
            _ticketService.BuyTicket(_userId, _tripId, _stopAId, _stopBId);

            var result = _ticketService.BuyTicket(
                _userId, _tripId, _stopAId, _stopCId);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorMessage, Is.EqualTo("No available seats."));
        }

        [Test]
        public void BuyTicket_WithInvalidStopOrder_ShouldFail()
        {
            var result = _ticketService.BuyTicket(
                _userId, _tripId, _stopBId, _stopAId);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorMessage, Is.EqualTo("Invalid stops."));
        }

        [Test]
        public void BuyTicket_FullRoute_ShouldCalculateCorrectPrice()
        {
            var result = _ticketService.BuyTicket(
                _userId, _tripId, _stopAId, _stopCId);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Price, Is.EqualTo((180 + 500) * 5m));
        }
    }
}