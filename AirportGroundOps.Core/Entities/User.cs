using Microsoft.AspNetCore.Identity;
using AirportGroundOps.Core.Enums;

namespace AirportGroundOps.Core.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }

        public int? GroundTeamId { get; set; }
        public GroundTeam? GroundTeam { get; set; }
    }
}
