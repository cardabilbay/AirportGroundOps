using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.API.DTOs.TaskAssignments
{
    // Request DTOs
    public class CreateTaskAssignmentRequest
    {
        public int FlightId { get; set; }
        public int GroundTeamId { get; set; }
        public TaskType TaskType { get; set; }

        public TaskAssignment ToEntity()
        {
            return new TaskAssignment
            {
                FlightId = FlightId,
                GroundTeamId = GroundTeamId,
                TaskType = TaskType,
                Status = TaskStatus.Pending
            };
        }
    }

    public class AssignTaskRequest
    {
        public int GroundTeamId { get; set; }
    }

    public class UpdateTaskStatusRequest
    {
        public TaskStatus Status { get; set; }
        public string? Notes { get; set; }
    }

    public class CancelTaskRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class CompleteTaskRequest
    {
        public string? Notes { get; set; }
    }

    // Response DTOs
    public class TaskAssignmentResponse
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public int GroundTeamId { get; set; }
        public string GroundTeamName { get; set; } = string.Empty;
        public string TaskType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
        public string? CancellationReason { get; set; }

        public static TaskAssignmentResponse FromEntity(TaskAssignment task)
        {
            return new TaskAssignmentResponse
            {
                Id = task.Id,
                FlightId = task.FlightId,
                FlightNumber = task.Flight?.FlightNumber ?? string.Empty,
                GroundTeamId = task.GroundTeamId,
                GroundTeamName = task.GroundTeam?.TeamName ?? string.Empty,
                TaskType = task.TaskType.ToString(),
                Status = task.Status.ToString(),
                StartedAt = task.StartedAt,
                CompletedAt = task.CompletedAt,
                Notes = task.Notes,
                CancellationReason = task.CancellationReason
            };
        }
    }

    public class TaskAssignmentDetailResponse : TaskAssignmentResponse
    {
        public FlightInfoResponse Flight { get; set; } = null!;
        public GroundTeamInfoResponse GroundTeam { get; set; } = null!;
        public TimeSpan? Duration { get; set; }

        public static new TaskAssignmentDetailResponse FromEntity(TaskAssignment task)
        {
            TimeSpan? duration = null;
            if (task.StartedAt.HasValue && task.CompletedAt.HasValue)
            {
                duration = task.CompletedAt.Value - task.StartedAt.Value;
            }

            return new TaskAssignmentDetailResponse
            {
                Id = task.Id,
                FlightId = task.FlightId,
                FlightNumber = task.Flight?.FlightNumber ?? string.Empty,
                GroundTeamId = task.GroundTeamId,
                GroundTeamName = task.GroundTeam?.TeamName ?? string.Empty,
                TaskType = task.TaskType.ToString(),
                Status = task.Status.ToString(),
                StartedAt = task.StartedAt,
                CompletedAt = task.CompletedAt,
                Notes = task.Notes,
                CancellationReason = task.CancellationReason,
                Flight = task.Flight != null ? FlightInfoResponse.FromEntity(task.Flight) : null!,
                GroundTeam = task.GroundTeam != null ? GroundTeamInfoResponse.FromEntity(task.GroundTeam) : null!,
                Duration = duration
            };
        }
    }

    public class FlightInfoResponse
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string AircraftType { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Gate { get; set; }

        public static FlightInfoResponse FromEntity(Flight flight)
        {
            return new FlightInfoResponse
            {
                Id = flight.Id,
                FlightNumber = flight.FlightNumber,
                AircraftType = flight.AircraftType,
                Origin = flight.Origin,
                Destination = flight.Destination,
                Status = flight.Status.ToString(),
                Gate = flight.Gate
            };
        }
    }

    public class GroundTeamInfoResponse
    {
        public int Id { get; set; }
        public string TeamCode { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string TeamType { get; set; } = string.Empty;

        public static GroundTeamInfoResponse FromEntity(GroundTeam team)
        {
            return new GroundTeamInfoResponse
            {
                Id = team.Id,
                TeamCode = team.TeamCode,
                TeamName = team.TeamName,
                TeamType = team.TeamType.ToString()
            };
        }
    }

    public class TaskAssignmentListItemResponse
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string TaskType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string GroundTeamName { get; set; } = string.Empty;
        public TimeSpan? TimeElapsed { get; set; }

        public static TaskAssignmentListItemResponse FromEntity(TaskAssignment task)
        {
            TimeSpan? elapsed = null;
            if (task.StartedAt.HasValue)
            {
                elapsed = DateTime.UtcNow - task.StartedAt.Value;
            }

            return new TaskAssignmentListItemResponse
            {
                Id = task.Id,
                FlightNumber = task.Flight?.FlightNumber ?? string.Empty,
                TaskType = task.TaskType.ToString(),
                Status = task.Status.ToString(),
                GroundTeamName = task.GroundTeam?.TeamName ?? string.Empty,
                TimeElapsed = elapsed
            };
        }
    }

    public class TeamTaskSummaryResponse
    {
        public int TaskId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string TaskType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? Deadline { get; set; }

        public static TeamTaskSummaryResponse FromEntity(TaskAssignment task)
        {
            return new TeamTaskSummaryResponse
            {
                TaskId = task.Id,
                FlightNumber = task.Flight?.FlightNumber ?? string.Empty,
                TaskType = task.TaskType.ToString(),
                Status = task.Status.ToString(),
                Deadline = task.Flight?.ScheduledDeparture
            };
        }
    }
}
