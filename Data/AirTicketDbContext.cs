using Microsoft.EntityFrameworkCore;
using AirTicketBooking_WebAPI.Models;

namespace AirTicketBooking_WebAPI.Data
{
    public class AirTicketDbContext : DbContext
    {
        public AirTicketDbContext(DbContextOptions<AirTicketDbContext> options)
            : base(options)
        {
        }

        public DbSet<Flight> Flights { get; set; }
    }
}
