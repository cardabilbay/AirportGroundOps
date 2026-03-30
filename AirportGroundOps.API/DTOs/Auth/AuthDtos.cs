using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;

namespace AirportGroundOps.API.DTOs.Auth
{
    // Request DTOs
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RefreshRequest
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class LogoutRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class RevokeRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }

    // Response DTOs
    public class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public string TokenType { get; set; } = "Bearer";
    }

    public class UserInfoResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public GroundTeamSummaryResponse? GroundTeam { get; set; }

        public static UserInfoResponse FromEntity(ApplicationUser user)
        {
            return new UserInfoResponse
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Role = user.Role.ToString(),
                IsActive = user.IsActive,
                GroundTeam = user.GroundTeam != null ? GroundTeamSummaryResponse.FromEntity(user.GroundTeam) : null
            };
        }
    }

    public class GroundTeamSummaryResponse
    {
        public int Id { get; set; }
        public string TeamCode { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string TeamType { get; set; } = string.Empty;

        public static GroundTeamSummaryResponse FromEntity(GroundTeam team)
        {
            return new GroundTeamSummaryResponse
            {
                Id = team.Id,
                TeamCode = team.TeamCode,
                TeamName = team.TeamName,
                TeamType = team.TeamType.ToString()
            };
        }
    }

    public class AuthErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? Code { get; set; }
    }
}
