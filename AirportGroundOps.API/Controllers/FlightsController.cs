using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Services;
using AirportGroundOps.API.DTOs.Flights;

namespace AirportGroundOps.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FlightsController : ControllerBase
    {
        private readonly FlightService _flightService;

        public FlightsController(FlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlightListItemResponse>>> GetAll()
        {
            var flights = await _flightService.GetAllAsync();
            var response = flights.Select(FlightListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<FlightListItemResponse>>> GetActive()
        {
            var flights = await _flightService.GetActiveFlightsAsync();
            var response = flights.Select(FlightListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<FlightListItemResponse>>> GetByStatus(FlightStatus status)
        {
            var flights = await _flightService.GetByStatusAsync(status);
            var response = flights.Select(FlightListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("by-gate/{gate}")]
        public async Task<ActionResult<IEnumerable<FlightListItemResponse>>> GetByGate(string gate)
        {
            var flights = await _flightService.GetByGateAsync(gate);
            var response = flights.Select(FlightListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FlightDetailResponse>> GetById(int id)
        {
            var flight = await _flightService.GetByIdAsync(id);
            if (flight == null)
                return NotFound();

            return Ok(FlightDetailResponse.FromEntity(flight));
        }

        [HttpGet("by-number/{flightNumber}")]
        public async Task<ActionResult<FlightResponse>> GetByFlightNumber(string flightNumber)
        {
            var flight = await _flightService.GetByFlightNumberAsync(flightNumber);
            if (flight == null)
                return NotFound();

            return Ok(FlightResponse.FromEntity(flight));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<ActionResult<FlightResponse>> Create(CreateFlightRequest request)
        {
            var flight = request.ToEntity();
            var created = await _flightService.CreateAsync(flight);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, FlightResponse.FromEntity(created));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<ActionResult<FlightResponse>> Update(int id, UpdateFlightRequest request)
        {
            var flight = await _flightService.GetByIdAsync(id);
            if (flight == null)
                return NotFound();

            if (!string.IsNullOrEmpty(request.AircraftType))
                flight.AircraftType = request.AircraftType;
            if (!string.IsNullOrEmpty(request.Origin))
                flight.Origin = request.Origin;
            if (!string.IsNullOrEmpty(request.Destination))
                flight.Destination = request.Destination;
            if (request.ScheduledArrival.HasValue)
                flight.ScheduledArrival = request.ScheduledArrival.Value;
            if (request.ScheduledDeparture.HasValue)
                flight.ScheduledDeparture = request.ScheduledDeparture.Value;

            await _flightService.UpdateAsync(flight);
            return Ok(FlightResponse.FromEntity(flight));
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<ActionResult<FlightResponse>> UpdateStatus(int id, UpdateFlightStatusRequest request)
        {
            await _flightService.UpdateStatusAsync(id, request.Status);
            var flight = await _flightService.GetByIdAsync(id);
            return Ok(FlightResponse.FromEntity(flight!));
        }

        [HttpPatch("{id:int}/gate")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<ActionResult<FlightResponse>> AssignGate(int id, AssignGateRequest request)
        {
            await _flightService.AssignGateAsync(id, request.Gate, request.ParkingPosition);
            var flight = await _flightService.GetByIdAsync(id);
            return Ok(FlightResponse.FromEntity(flight!));
        }

        [HttpGet("{id:int}/ready-for-departure")]
        public async Task<ActionResult<bool>> IsReadyForDeparture(int id)
        {
            var result = await _flightService.IsReadyForDepartureAsync(id);
            return Ok(result);
        }

        [HttpGet("{id:int}/task-completion")]
        public async Task<ActionResult<double>> GetTaskCompletionPercentage(int id)
        {
            var result = await _flightService.GetTaskCompletionPercentageAsync(id);
            return Ok(result);
        }
    }
}
