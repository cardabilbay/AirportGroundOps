using AirportGroundOps.Core.Enums;

namespace AirportGroundOps.Core.Entities
{
    public class GroundTeam
    {
        public int Id { get; set; }
        public string TeamCode { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public TeamType TeamType { get; set; }
        public bool IsActive { get; set; }

        public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
        public ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
    }
}
