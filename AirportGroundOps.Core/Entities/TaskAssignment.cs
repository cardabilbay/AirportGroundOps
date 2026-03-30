namespace AirportGroundOps.Core.Entities
{
    public class TaskAssignment
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public int GroundTeamId { get; set; }
        public Enums.TaskType TaskType { get; set; }
        public Enums.TaskStatus Status { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
        public string? CancellationReason { get; set; }

        public Flight Flight { get; set; } = null!;
        public GroundTeam GroundTeam { get; set; } = null!;
    }
}
