using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Repositories;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.Infrastructure.Services
{
    public class FlightService
    {
        private readonly FlightRepository _repository;

        public FlightService(FlightRepository repository)
        {
            _repository = repository;
        }

        public async Task<Flight?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Flight?> GetByFlightNumberAsync(string flightNumber)
        {
            return await _repository.GetByFlightNumberAsync(flightNumber);
        }

        public async Task<IEnumerable<Flight>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<Flight>> GetByStatusAsync(FlightStatus status)
        {
            return await _repository.GetByStatusAsync(status);
        }

        public async Task<IEnumerable<Flight>> GetActiveFlightsAsync()
        {
            return await _repository.GetActiveFlightsAsync();
        }

        public async Task<IEnumerable<Flight>> GetByGateAsync(string gate)
        {
            return await _repository.GetByGateAsync(gate);
        }

        public async Task<Flight> CreateAsync(Flight flight)
        {
            if (string.IsNullOrWhiteSpace(flight.FlightNumber))
                throw new ArgumentException("Flight number is required");

            if (string.IsNullOrWhiteSpace(flight.AircraftType))
                throw new ArgumentException("Aircraft type is required");

            var existing = await _repository.GetByFlightNumberAsync(flight.FlightNumber);
            if (existing != null)
                throw new InvalidOperationException($"Flight with number {flight.FlightNumber} already exists");

            return await _repository.AddAsync(flight);
        }

        public async Task UpdateAsync(Flight flight)
        {
            if (!await _repository.ExistsAsync(flight.Id))
                throw new InvalidOperationException("Flight not found");

            await _repository.UpdateAsync(flight);
        }

        public async Task UpdateStatusAsync(int flightId, FlightStatus newStatus)
        {
            var flight = await _repository.GetByIdAsync(flightId);
            if (flight == null)
                throw new InvalidOperationException("Flight not found");

            ValidateStatusTransition(flight.Status, newStatus);

            await _repository.UpdateStatusAsync(flightId, newStatus);
        }

        public async Task AssignGateAsync(int flightId, string gate, string? parkingPosition)
        {
            if (string.IsNullOrWhiteSpace(gate))
                throw new ArgumentException("Gate is required");

            var flight = await _repository.GetByIdAsync(flightId);
            if (flight == null)
                throw new InvalidOperationException("Flight not found");

            var validStatuses = new[] { FlightStatus.TaxiingToGate, FlightStatus.AtGate };
            if (!validStatuses.Contains(flight.Status))
                throw new InvalidOperationException("Cannot assign gate: flight is not approaching or at gate");

            await _repository.AssignGateAsync(flightId, gate, parkingPosition);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.ExistsAsync(id);
        }

        public async Task<bool> IsReadyForDepartureAsync(int flightId)
        {
            var flight = await _repository.GetByIdAsync(flightId);
            if (flight == null)
                return false;

            var totalTasks = flight.TaskAssignments.Count;
            var completedTasks = flight.TaskAssignments.Count(t => t.Status == TaskStatus.Completed);

            return flight.Status == FlightStatus.PreparingForDeparture &&
                   totalTasks > 0 &&
                   completedTasks == totalTasks;
        }

        public async Task<double> GetTaskCompletionPercentageAsync(int flightId)
        {
            var flight = await _repository.GetByIdAsync(flightId);
            if (flight == null)
                return 0;

            var total = flight.TaskAssignments.Count;
            if (total == 0) return 0;

            var completed = flight.TaskAssignments.Count(t => t.Status == TaskStatus.Completed);
            return (completed * 100.0) / total;
        }

        private void ValidateStatusTransition(FlightStatus currentStatus, FlightStatus newStatus)
        {
            var validTransitions = new Dictionary<FlightStatus, FlightStatus[]>
            {
                [FlightStatus.Landed] = new[] { FlightStatus.TaxiingToGate },
                [FlightStatus.TaxiingToGate] = new[] { FlightStatus.AtGate },
                [FlightStatus.AtGate] = new[] { FlightStatus.DisembarkingPassengers },
                [FlightStatus.DisembarkingPassengers] = new[] { FlightStatus.BoardingPassengers },
                [FlightStatus.BoardingPassengers] = new[] { FlightStatus.PreparingForDeparture },
                [FlightStatus.PreparingForDeparture] = new[] { FlightStatus.ReadyForPushback },
                [FlightStatus.ReadyForPushback] = new[] { FlightStatus.Departed }
            };

            if (validTransitions.TryGetValue(currentStatus, out var validNextStatuses))
            {
                if (!validNextStatuses.Contains(newStatus))
                {
                    throw new InvalidOperationException(
                        $"Invalid status transition from {currentStatus} to {newStatus}");
                }
            }
        }
    }
}
