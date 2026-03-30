using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Services;
using AirportGroundOps.API.DTOs.GroundTeams;

namespace AirportGroundOps.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GroundTeamsController : ControllerBase
    {
        private readonly GroundTeamService _groundTeamService;

        public GroundTeamsController(GroundTeamService groundTeamService)
        {
            _groundTeamService = groundTeamService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GroundTeamResponse>>> GetAll()
        {
            var teams = await _groundTeamService.GetAllAsync();
            var response = teams.Select(GroundTeamResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<GroundTeamResponse>>> GetActive()
        {
            var teams = await _groundTeamService.GetActiveTeamsAsync();
            var response = teams.Select(GroundTeamResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("by-type/{teamType}")]
        public async Task<ActionResult<IEnumerable<GroundTeamResponse>>> GetByType(TeamType teamType)
        {
            var teams = await _groundTeamService.GetByTeamTypeAsync(teamType);
            var response = teams.Select(GroundTeamResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("available/{teamType}")]
        public async Task<ActionResult<IEnumerable<GroundTeamResponse>>> GetAvailable(TeamType teamType)
        {
            var teams = await _groundTeamService.GetAvailableTeamsAsync(teamType);
            var response = teams.Select(GroundTeamResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GroundTeamResponse>> GetById(int id)
        {
            var team = await _groundTeamService.GetByIdAsync(id);
            if (team == null)
                return NotFound();

            return Ok(GroundTeamResponse.FromEntity(team));
        }

        [HttpGet("by-code/{teamCode}")]
        public async Task<ActionResult<GroundTeamResponse>> GetByTeamCode(string teamCode)
        {
            var team = await _groundTeamService.GetByTeamCodeAsync(teamCode);
            if (team == null)
                return NotFound();

            return Ok(GroundTeamResponse.FromEntity(team));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<GroundTeamResponse>> Create(CreateGroundTeamRequest request)
        {
            var team = request.ToEntity();
            var created = await _groundTeamService.CreateAsync(team);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, GroundTeamResponse.FromEntity(created));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<GroundTeamResponse>> Update(int id, UpdateGroundTeamRequest request)
        {
            var team = await _groundTeamService.GetByIdAsync(id);
            if (team == null)
                return NotFound();

            if (!string.IsNullOrEmpty(request.TeamName))
                team.TeamName = request.TeamName;

            await _groundTeamService.UpdateAsync(team);
            return Ok(GroundTeamResponse.FromEntity(team));
        }

        [HttpPatch("{id:int}/active")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetActiveStatus(int id, [FromBody] bool isActive)
        {
            await _groundTeamService.SetActiveStatusAsync(id, isActive);
            return Ok(new { message = $"Team {(isActive ? "activated" : "deactivated")} successfully" });
        }

        [HttpGet("{id:int}/available")]
        public async Task<ActionResult<bool>> IsAvailable(int id)
        {
            var result = await _groundTeamService.IsTeamAvailableAsync(id);
            return Ok(result);
        }

        [HttpGet("{id:int}/completed-today")]
        public async Task<ActionResult<int>> GetCompletedTaskCountToday(int id)
        {
            var result = await _groundTeamService.GetCompletedTaskCountTodayAsync(id);
            return Ok(result);
        }
    }
}
