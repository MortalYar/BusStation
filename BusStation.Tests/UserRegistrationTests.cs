using NUnit.Framework;
using BusStation.Core.Data;
using BusStation.Core.Models;
using BusStation.Core.Repositories;
using BusStation.Core.Services;

namespace BusStation.Tests
{
    [TestFixture]
    public class UserRegistrationTests
    {
        private UserService _userService;
        private BusStationDbContext _context;

        [SetUp]
        public void Setup()
        {
            _context = TestDbContextFactory.CreateInMemory();
            var repo = new EfUserRepository(_context);
            _userService = new UserService(repo);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void Register_WithValidData_ShouldSucceed()
        {
            var user = new User
            {
                FirstName = "Иван",
                LastName = "Петров",
                Login = "ivan_petrov",
                PasswordHash = "securePass123"
            };

            var result = _userService.Register(user);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.UserId, Is.Not.Null);
        }

        [Test]
        public void Register_WithDuplicateLogin_ShouldFail()
        {
            var user1 = new User
            {
                FirstName = "Иван", LastName = "Петров",
                Login = "ivan", PasswordHash = "password123"
            };
            var user2 = new User
            {
                FirstName = "Пётр", LastName = "Иванов",
                Login = "ivan", PasswordHash = "otherPass123"
            };

            _userService.Register(user1);
            var result = _userService.Register(user2);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorMessage, Is.EqualTo("Login already exists."));
        }

        [Test]
        public void Register_WithShortPassword_ShouldFail()
        {
            var user = new User
            {
                FirstName = "Мария", LastName = "Сидорова",
                Login = "maria", PasswordHash = "short"
            };

            var result = _userService.Register(user);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorMessage,
                Is.EqualTo("Password must be at least 8 characters long."));
        }

        [Test]
        public void Register_WithEmptyLogin_ShouldFail()
        {
            var user = new User
            {
                FirstName = "Анна", LastName = "Козлова",
                Login = "", PasswordHash = "password123"
            };

            var result = _userService.Register(user);

            Assert.That(result.IsSuccess, Is.False);
        }

        [Test]
        public void Authenticate_WithValidCredentials_ShouldReturnUser()
        {
            var user = new User
            {
                FirstName = "Иван", LastName = "Петров",
                Login = "ivan_auth", PasswordHash = "securePass123"
            };
            _userService.Register(user);

            var result = _userService.Authenticate("ivan_auth", "securePass123");

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Login, Is.EqualTo("ivan_auth"));
        }

        [Test]
        public void Authenticate_WithWrongPassword_ShouldReturnNull()
        {
            var user = new User
            {
                FirstName = "Иван", LastName = "Петров",
                Login = "ivan_wrong", PasswordHash = "securePass123"
            };
            _userService.Register(user);

            var result = _userService.Authenticate("ivan_wrong", "wrongPass");

            Assert.That(result, Is.Null);
        }
    }
}