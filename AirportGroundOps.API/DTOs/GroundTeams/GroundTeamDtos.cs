using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.API.DTOs.GroundTeams
{
    // Request DTOs
    public class CreateGroundTeamRequest
    {
        public string TeamCode { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public TeamType TeamType { get; set; }

        public GroundTeam ToEntity()
        {
            return new GroundTeam
            {
                TeamCode = TeamCode,
                TeamName = TeamName,
                TeamType = TeamType,
                IsActive = true
            };
        }
    }

    public class UpdateGroundTeamRequest
    {
        public string? TeamName { get; set; }
    }

    // Response DTOs
    public class GroundTeamResponse
    {
        public int Id { get; set; }
        public string TeamCode { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string TeamType { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public static GroundTeamResponse FromEntity(GroundTeam team)
        {
            return new GroundTeamResponse
            {
                Id = team.Id,
                TeamCode = team.TeamCode,
                TeamName = team.TeamName,
                TeamType = team.TeamType.ToString(),
                IsActive = team.IsActive
            };
        }
    }

    public class GroundTeamDetailResponse : GroundTeamResponse
    {
        public List<TeamMemberResponse> Members { get; set; } = new();
        public int ActiveTaskCount { get; set; }
        public int CompletedTasksToday { get; set; }

        public static new GroundTeamDetailResponse FromEntity(GroundTeam team, int completedToday = 0)
        {
            var activeTasks = team.TaskAssignments.Count(t => 
                t.Status == TaskStatus.Accepted || t.Status == TaskStatus.InProgress);

            return new GroundTeamDetailResponse
            {
                Id = team.Id,
                TeamCode = team.TeamCode,
                TeamName = team.TeamName,
                TeamType = team.TeamType.ToString(),
                IsActive = team.IsActive,
                Members = team.Members.Select(TeamMemberResponse.FromEntity).ToList(),
                ActiveTaskCount = activeTasks,
                CompletedTasksToday = completedToday
            };
        }
    }

    public class TeamMemberResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public static TeamMemberResponse FromEntity(ApplicationUser user)
        {
            return new TeamMemberResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty
            };
        }
    }

    public class GroundTeamListItemResponse
    {
        public int Id { get; set; }
        public string TeamCode { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string TeamType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int MemberCount { get; set; }
        public bool IsAvailable { get; set; }

        public static GroundTeamListItemResponse FromEntity(GroundTeam team, bool isAvailable = true)
        {
            return new GroundTeamListItemResponse
            {
                Id = team.Id,
                TeamCode = team.TeamCode,
                TeamName = team.TeamName,
                TeamType = team.TeamType.ToString(),
                IsActive = team.IsActive,
                MemberCount = team.Members.Count,
                IsAvailable = isAvailable && team.IsActive
            };
        }
    }
}
