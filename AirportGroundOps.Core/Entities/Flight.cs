using AirportGroundOps.Core.Enums;

namespace AirportGroundOps.Core.Entities
{
    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string AircraftType { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime ScheduledArrival { get; set; }
        public DateTime? ActualArrival { get; set; }
        public DateTime ScheduledDeparture { get; set; }
        public DateTime? ActualDeparture { get; set; }
        public FlightStatus Status { get; set; }
        public string? Gate { get; set; }
        public string? ParkingPosition { get; set; }

        public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
    }
}
