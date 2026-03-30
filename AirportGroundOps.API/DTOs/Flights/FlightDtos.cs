using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.API.DTOs.Flights
{
    // Request DTOs
    public class CreateFlightRequest
    {
        public string FlightNumber { get; set; } = string.Empty;
        public string AircraftType { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime ScheduledArrival { get; set; }
        public DateTime ScheduledDeparture { get; set; }

        public Flight ToEntity()
        {
            return new Flight
            {
                FlightNumber = FlightNumber,
                AircraftType = AircraftType,
                RegistrationNumber = RegistrationNumber,
                Origin = Origin,
                Destination = Destination,
                ScheduledArrival = ScheduledArrival,
                ScheduledDeparture = ScheduledDeparture,
                Status = FlightStatus.Landed
            };
        }
    }

    public class UpdateFlightRequest
    {
        public string? AircraftType { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public DateTime? ScheduledArrival { get; set; }
        public DateTime? ScheduledDeparture { get; set; }
    }

    public class UpdateFlightStatusRequest
    {
        public FlightStatus Status { get; set; }
    }

    public class AssignGateRequest
    {
        public string Gate { get; set; } = string.Empty;
        public string? ParkingPosition { get; set; }
    }

    // Response DTOs
    public class FlightResponse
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
        public string Status { get; set; } = string.Empty;
        public string? Gate { get; set; }
        public string? ParkingPosition { get; set; }

        public static FlightResponse FromEntity(Flight flight)
        {
            return new FlightResponse
            {
                Id = flight.Id,
                FlightNumber = flight.FlightNumber,
                AircraftType = flight.AircraftType,
                RegistrationNumber = flight.RegistrationNumber,
                Origin = flight.Origin,
                Destination = flight.Destination,
                ScheduledArrival = flight.ScheduledArrival,
                ActualArrival = flight.ActualArrival,
                ScheduledDeparture = flight.ScheduledDeparture,
                ActualDeparture = flight.ActualDeparture,
                Status = flight.Status.ToString(),
                Gate = flight.Gate,
                ParkingPosition = flight.ParkingPosition
            };
        }
    }

    public class FlightDetailResponse : FlightResponse
    {
        public List<TaskSummaryResponse> TaskAssignments { get; set; } = new();
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public bool ReadyForDeparture { get; set; }

        public static new FlightDetailResponse FromEntity(Flight flight)
        {
            var completedCount = flight.TaskAssignments.Count(t => t.Status == TaskStatus.Completed);
            var totalCount = flight.TaskAssignments.Count;

            return new FlightDetailResponse
            {
                Id = flight.Id,
                FlightNumber = flight.FlightNumber,
                AircraftType = flight.AircraftType,
                RegistrationNumber = flight.RegistrationNumber,
                Origin = flight.Origin,
                Destination = flight.Destination,
                ScheduledArrival = flight.ScheduledArrival,
                ActualArrival = flight.ActualArrival,
                ScheduledDeparture = flight.ScheduledDeparture,
                ActualDeparture = flight.ActualDeparture,
                Status = flight.Status.ToString(),
                Gate = flight.Gate,
                ParkingPosition = flight.ParkingPosition,
                TaskAssignments = flight.TaskAssignments.Select(TaskSummaryResponse.FromEntity).ToList(),
                TotalTasks = totalCount,
                CompletedTasks = completedCount,
                ReadyForDeparture = flight.Status == FlightStatus.PreparingForDeparture && 
                                   totalCount > 0 && 
                                   completedCount == totalCount
            };
        }
    }

    public class TaskSummaryResponse
    {
        public int Id { get; set; }
        public string TaskType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? GroundTeamName { get; set; }

        public static TaskSummaryResponse FromEntity(TaskAssignment task)
        {
            return new TaskSummaryResponse
            {
                Id = task.Id,
                TaskType = task.TaskType.ToString(),
                Status = task.Status.ToString(),
                GroundTeamName = task.GroundTeam?.TeamName
            };
        }
    }

    public class FlightListItemResponse
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Gate { get; set; }
        public DateTime ScheduledDeparture { get; set; }
        public int TaskProgressPercent { get; set; }

        public static FlightListItemResponse FromEntity(Flight flight)
        {
            var total = flight.TaskAssignments.Count;
            var completed = flight.TaskAssignments.Count(t => t.Status == TaskStatus.Completed);
            var percent = total > 0 ? (completed * 100 / total) : 0;

            return new FlightListItemResponse
            {
                Id = flight.Id,
                FlightNumber = flight.FlightNumber,
                Status = flight.Status.ToString(),
                Gate = flight.Gate,
                ScheduledDeparture = flight.ScheduledDeparture,
                TaskProgressPercent = percent
            };
        }
    }
}
