using ConsoleApp1.Models.Airline;
using Microsoft.EntityFrameworkCore;


namespace ConsoleApp1.data
{
    public class AirlineDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=AirlineDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        public AirlineDbContext() { }
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<AircraftRoute> AircraftRoutes { get; set; }
    }
}
