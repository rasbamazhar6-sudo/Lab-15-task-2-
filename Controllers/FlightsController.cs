using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AirTicketBooking_WebAPI.Data;
using AirTicketBooking_WebAPI.Models;

namespace AirTicketBooking_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightsController : ControllerBase
    {
        private readonly AirTicketDbContext _context;

        public FlightsController(AirTicketDbContext context)
        {
            _context = context;
        }

        // GET: api/flights
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Flight>>> GetFlights()
        {
            return await _context.Flights.ToListAsync();
        }

        // GET: api/flights/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Flight>> GetFlight(int id)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight == null)
                return NotFound();

            return flight;
        }

        // POST: api/flights
        [HttpPost]
        public async Task<ActionResult<Flight>> CreateFlight(Flight flight)
        {
            if (flight.FromCity == flight.ToCity)
                return BadRequest("FromCity and ToCity cannot be the same.");

            if (flight.DepartureTime >= flight.ArrivalTime)
                return BadRequest("Departure time must be before arrival time.");

            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFlight),
                new { id = flight.FlightId }, flight);
        }

        // PUT: api/flights/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFlight(int id, Flight flight)
        {
            if (id != flight.FlightId)
                return BadRequest();

            if (flight.FromCity == flight.ToCity)
                return BadRequest("FromCity and ToCity cannot be the same.");

            if (flight.DepartureTime >= flight.ArrivalTime)
                return BadRequest("Departure time must be before arrival time.");

            _context.Entry(flight).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/flights/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlight(int id)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight == null)
                return NotFound();

            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
