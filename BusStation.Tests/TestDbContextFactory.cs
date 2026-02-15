using Microsoft.EntityFrameworkCore;
using BusStation.Core.Data;

namespace BusStation.Tests
{
    public static class TestDbContextFactory
    {
        public static BusStationDbContext CreateInMemory()
        {
            var options = new DbContextOptionsBuilder<BusStationDbContext>()
                .UseSqlite("Filename=:memory:")
                .Options;
            var ctx = new BusStationDbContext(options);
            ctx.Database.OpenConnection();
            ctx.Database.EnsureCreated();
            return ctx;
        }
    }
}