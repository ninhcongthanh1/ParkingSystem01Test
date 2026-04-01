using Microsoft.EntityFrameworkCore;
using ParkingSystem.Models;
using static System.Net.Mime.MediaTypeNames;

namespace ParkingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<ParkingSpot> ParkingSpots { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Price> Prices { get; set; }
        public DbSet<MonthlyTicket> MonthlyTickets { get; set; }
    }
}