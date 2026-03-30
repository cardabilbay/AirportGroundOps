using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Repositories;

namespace AirportGroundOps.Infrastructure.Services
{
    public class GroundTeamService
    {
        private readonly GroundTeamRepository _repository;
        private readonly TaskAssignmentRepository _taskAssignmentRepository;

        public GroundTeamService(
            GroundTeamRepository repository,
            TaskAssignmentRepository taskAssignmentRepository)
        {
            _repository = repository;
            _taskAssignmentRepository = taskAssignmentRepository;
        }

        public async Task<GroundTeam?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<GroundTeam?> GetByTeamCodeAsync(string teamCode)
        {
            return await _repository.GetByTeamCodeAsync(teamCode);
        }

        public async Task<IEnumerable<GroundTeam>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<GroundTeam>> GetActiveTeamsAsync()
        {
            return await _repository.GetActiveTeamsAsync();
        }

        public async Task<IEnumerable<GroundTeam>> GetByTeamTypeAsync(TeamType teamType)
        {
            return await _repository.GetByTeamTypeAsync(teamType);
        }

        public async Task<IEnumerable<GroundTeam>> GetAvailableTeamsAsync(TeamType teamType)
        {
            var teams = await _repository.GetByTeamTypeAsync(teamType);
            var result = new List<GroundTeam>();
            foreach (var team in teams)
            {
                var hasActiveTasks = await _taskAssignmentRepository.HasActiveTasksAsync(team.Id);
                if (!hasActiveTasks)
                {
                    result.Add(team);
                }
            }
            return result;
        }

        public async Task<GroundTeam> CreateAsync(GroundTeam team)
        {
            if (string.IsNullOrWhiteSpace(team.TeamCode))
                throw new ArgumentException("Team code is required");

            if (string.IsNullOrWhiteSpace(team.TeamName))
                throw new ArgumentException("Team name is required");

            if (await _repository.TeamCodeExistsAsync(team.TeamCode))
                throw new InvalidOperationException($"Team with code {team.TeamCode} already exists");

            return await _repository.AddAsync(team);
        }

        public async Task UpdateAsync(GroundTeam team)
        {
            if (!await _repository.ExistsAsync(team.Id))
                throw new InvalidOperationException("Team not found");

            await _repository.UpdateAsync(team);
        }

        public async Task SetActiveStatusAsync(int teamId, bool isActive)
        {
            var team = await _repository.GetByIdAsync(teamId);
            if (team == null)
                throw new InvalidOperationException("Team not found");

            if (!isActive)
            {
                var hasActiveTasks = await _taskAssignmentRepository.HasActiveTasksAsync(teamId);
                if (hasActiveTasks)
                    throw new InvalidOperationException("Cannot deactivate team with active tasks");
            }

            await _repository.SetActiveStatusAsync(teamId, isActive);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.ExistsAsync(id);
        }

        public async Task<bool> TeamCodeExistsAsync(string teamCode)
        {
            return await _repository.TeamCodeExistsAsync(teamCode);
        }

        public async Task<int> GetCompletedTaskCountTodayAsync(int teamId)
        {
            var today = DateTime.UtcNow.Date;
            return await _taskAssignmentRepository.GetCompletedTaskCountAsync(teamId, today);
        }

        public async Task<bool> IsTeamAvailableAsync(int teamId)
        {
            var team = await _repository.GetByIdAsync(teamId);
            if (team == null || !team.IsActive)
                return false;

            return !await _taskAssignmentRepository.HasActiveTasksAsync(teamId);
        }
    }
}
