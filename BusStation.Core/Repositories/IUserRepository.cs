using BusStation.Core.Models;

namespace BusStation.Core.Repositories
{
    public interface IUserRepository
    {
        User GetByLogin(string login);
        void Add(User user);
    }
}