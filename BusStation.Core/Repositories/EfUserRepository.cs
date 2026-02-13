using System.Linq;
using BusStation.Core.Data;
using BusStation.Core.Models;

namespace BusStation.Core.Repositories
{
    public class EfUserRepository : IUserRepository
    {
        private readonly BusStationDbContext _context;

        public EfUserRepository(BusStationDbContext context)
        {
            _context = context;
        }

        public User GetByLogin(string login)
        {
            return _context.Users.FirstOrDefault(u => u.Login == login);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }
    }
}