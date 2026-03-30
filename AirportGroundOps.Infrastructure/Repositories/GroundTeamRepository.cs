using Microsoft.EntityFrameworkCore;
using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Data;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.Infrastructure.Repositories
{
    public class GroundTeamRepository
    {
        private readonly AirportDbContext _context;

        public GroundTeamRepository(AirportDbContext context)
        {
            _context = context;
        }

        public async Task<GroundTeam?> GetByIdAsync(int id)
        {
            return await _context.GroundTeams
                .Include(t => t.Members)
                .Include(t => t.TaskAssignments)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<GroundTeam?> GetByTeamCodeAsync(string teamCode)
        {
            return await _context.GroundTeams
                .Include(t => t.Members)
                .Include(t => t.TaskAssignments)
                .FirstOrDefaultAsync(t => t.TeamCode == teamCode);
        }

        public async Task<IEnumerable<GroundTeam>> GetAllAsync()
        {
            return await _context.GroundTeams
                .Include(t => t.Members)
                .OrderBy(t => t.TeamCode)
                .ToListAsync();
        }

        public async Task<IEnumerable<GroundTeam>> GetActiveTeamsAsync()
        {
            return await _context.GroundTeams
                .Include(t => t.Members)
                .Where(t => t.IsActive)
                .OrderBy(t => t.TeamCode)
                .ToListAsync();
        }

        public async Task<IEnumerable<GroundTeam>> GetByTeamTypeAsync(TeamType teamType)
        {
            return await _context.GroundTeams
                .Include(t => t.Members)
                .Where(t => t.TeamType == teamType && t.IsActive)
                .OrderBy(t => t.TeamCode)
                .ToListAsync();
        }

        public async Task<IEnumerable<GroundTeam>> GetAvailableTeamsAsync(TeamType teamType)
        {
            // Teams that are active and don't have in-progress tasks
            var busyTeamIds = await _context.TaskAssignments
                .Where(ta => ta.Status == TaskStatus.InProgress)
                .Select(ta => ta.GroundTeamId)
                .Distinct()
                .ToListAsync();

            return await _context.GroundTeams
                .Include(t => t.Members)
                .Where(t => t.TeamType == teamType && t.IsActive && !busyTeamIds.Contains(t.Id))
                .OrderBy(t => t.TeamCode)
                .ToListAsync();
        }

        public async Task<GroundTeam> AddAsync(GroundTeam team)
        {
            _context.GroundTeams.Add(team);
            await _context.SaveChangesAsync();
            return team;
        }

        public async Task UpdateAsync(GroundTeam team)
        {
            _context.GroundTeams.Update(team);
            await _context.SaveChangesAsync();
        }

        public async Task SetActiveStatusAsync(int teamId, bool isActive)
        {
            var team = await _context.GroundTeams.FindAsync(teamId);
            if (team != null)
            {
                team.IsActive = isActive;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.GroundTeams.AnyAsync(t => t.Id == id);
        }

        public async Task<bool> TeamCodeExistsAsync(string teamCode)
        {
            return await _context.GroundTeams.AnyAsync(t => t.TeamCode == teamCode);
        }
    }
}
