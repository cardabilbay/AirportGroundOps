using Microsoft.EntityFrameworkCore;
using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Data;

namespace AirportGroundOps.Infrastructure.Repositories
{
    public class FlightRepository
    {
        private readonly AirportDbContext _context;

        public FlightRepository(AirportDbContext context)
        {
            _context = context;
        }

        public async Task<Flight?> GetByIdAsync(int id)
        {
            return await _context.Flights
                .Include(f => f.TaskAssignments)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Flight?> GetByFlightNumberAsync(string flightNumber)
        {
            return await _context.Flights
                .Include(f => f.TaskAssignments)
                .FirstOrDefaultAsync(f => f.FlightNumber == flightNumber);
        }

        public async Task<IEnumerable<Flight>> GetAllAsync()
        {
            return await _context.Flights
                .Include(f => f.TaskAssignments)
                .OrderByDescending(f => f.ScheduledArrival)
                .ToListAsync();
        }

        public async Task<IEnumerable<Flight>> GetByStatusAsync(FlightStatus status)
        {
            return await _context.Flights
                .Include(f => f.TaskAssignments)
                .Where(f => f.Status == status)
                .OrderBy(f => f.ScheduledArrival)
                .ToListAsync();
        }

        public async Task<IEnumerable<Flight>> GetActiveFlightsAsync()
        {
            var activeStatuses = new[]
            {
                FlightStatus.Landed,
                FlightStatus.TaxiingToGate,
                FlightStatus.AtGate,
                FlightStatus.DisembarkingPassengers,
                FlightStatus.BoardingPassengers,
                FlightStatus.PreparingForDeparture,
                FlightStatus.ReadyForPushback
            };

            return await _context.Flights
                .Include(f => f.TaskAssignments)
                .Where(f => activeStatuses.Contains(f.Status))
                .OrderBy(f => f.ScheduledDeparture)
                .ToListAsync();
        }

        public async Task<IEnumerable<Flight>> GetByGateAsync(string gate)
        {
            return await _context.Flights
                .Include(f => f.TaskAssignments)
                .Where(f => f.Gate == gate)
                .OrderBy(f => f.ScheduledArrival)
                .ToListAsync();
        }

        public async Task<Flight> AddAsync(Flight flight)
        {
            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();
            return flight;
        }

        public async Task UpdateAsync(Flight flight)
        {
            _context.Flights.Update(flight);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int flightId, FlightStatus newStatus)
        {
            var flight = await _context.Flights.FindAsync(flightId);
            if (flight != null)
            {
                flight.Status = newStatus;

                if (newStatus == FlightStatus.Landed)
                    flight.ActualArrival = DateTime.UtcNow;
                else if (newStatus == FlightStatus.Departed)
                    flight.ActualDeparture = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }
        }

        public async Task AssignGateAsync(int flightId, string gate, string? parkingPosition)
        {
            var flight = await _context.Flights.FindAsync(flightId);
            if (flight != null)
            {
                flight.Gate = gate;
                flight.ParkingPosition = parkingPosition;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Flights.AnyAsync(f => f.Id == id);
        }
    }
}
