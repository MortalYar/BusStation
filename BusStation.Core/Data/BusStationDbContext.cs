using Microsoft.EntityFrameworkCore;
using BusStation.Core.Models;

namespace BusStation.Core.Data
{
    public class BusStationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Stop> Stops { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<RouteStop> RouteStops { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        public BusStationDbContext(DbContextOptions<BusStationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Login)
                .IsUnique();

            modelBuilder.Entity<Stop>()
                .HasIndex(s => s.Name)
                .IsUnique();

            modelBuilder.Entity<RouteStop>()
                .HasOne(rs => rs.Route)
                .WithMany(r => r.Stops)
                .HasForeignKey(rs => rs.RouteId);

            modelBuilder.Entity<RouteStop>()
                .HasOne(rs => rs.Stop)
                .WithMany()
                .HasForeignKey(rs => rs.StopId);

            base.OnModelCreating(modelBuilder);
        }
    }
}