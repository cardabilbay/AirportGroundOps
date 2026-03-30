using Microsoft.EntityFrameworkCore;
using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Data;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.Infrastructure.Repositories
{
    public class TaskAssignmentRepository
    {
        private readonly AirportDbContext _context;

        public TaskAssignmentRepository(AirportDbContext context)
        {
            _context = context;
        }

        public async Task<TaskAssignment?> GetByIdAsync(int id)
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Flight)
                .Include(ta => ta.GroundTeam)
                .FirstOrDefaultAsync(ta => ta.Id == id);
        }

        public async Task<IEnumerable<TaskAssignment>> GetAllAsync()
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Flight)
                .Include(ta => ta.GroundTeam)
                .OrderByDescending(ta => ta.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetByFlightAsync(int flightId)
        {
            return await _context.TaskAssignments
                .Include(ta => ta.GroundTeam)
                .Where(ta => ta.FlightId == flightId)
                .OrderBy(ta => ta.TaskType)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetByGroundTeamAsync(int groundTeamId)
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Flight)
                .Where(ta => ta.GroundTeamId == groundTeamId)
                .OrderByDescending(ta => ta.StartedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetByStatusAsync(TaskStatus status)
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Flight)
                .Include(ta => ta.GroundTeam)
                .Where(ta => ta.Status == status)
                .OrderBy(ta => ta.StartedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetPendingTasksAsync()
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Flight)
                .Include(ta => ta.GroundTeam)
                .Where(ta => ta.Status == TaskStatus.Pending)
                .OrderBy(ta => ta.Flight.ScheduledDeparture)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetInProgressTasksAsync()
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Flight)
                .Include(ta => ta.GroundTeam)
                .Where(ta => ta.Status == TaskStatus.InProgress)
                .OrderBy(ta => ta.StartedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetTasksByTeamAndStatusAsync(int groundTeamId, TaskStatus status)
        {
            return await _context.TaskAssignments
                .Include(ta => ta.Flight)
                .Where(ta => ta.GroundTeamId == groundTeamId && ta.Status == status)
                .OrderBy(ta => ta.Flight.ScheduledDeparture)
                .ToListAsync();
        }

        public async Task<TaskAssignment> AddAsync(TaskAssignment taskAssignment)
        {
            _context.TaskAssignments.Add(taskAssignment);
            await _context.SaveChangesAsync();
            return taskAssignment;
        }

        public async Task UpdateAsync(TaskAssignment taskAssignment)
        {
            _context.TaskAssignments.Update(taskAssignment);
            await _context.SaveChangesAsync();
        }

        public async Task AcceptTaskAsync(int taskId)
        {
            var task = await _context.TaskAssignments.FindAsync(taskId);
            if (task != null && task.Status == TaskStatus.Pending)
            {
                task.Status = TaskStatus.Accepted;
                await _context.SaveChangesAsync();
            }
        }

        public async Task StartTaskAsync(int taskId)
        {
            var task = await _context.TaskAssignments.FindAsync(taskId);
            if (task != null && (task.Status == TaskStatus.Pending || task.Status == TaskStatus.Accepted))
            {
                task.Status = TaskStatus.InProgress;
                task.StartedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task CompleteTaskAsync(int taskId, string? notes = null)
        {
            var task = await _context.TaskAssignments.FindAsync(taskId);
            if (task != null && task.Status == TaskStatus.InProgress)
            {
                task.Status = TaskStatus.Completed;
                task.CompletedAt = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(notes))
                    task.Notes = notes;
                await _context.SaveChangesAsync();
            }
        }

        public async Task CancelTaskAsync(int taskId, string reason)
        {
            var task = await _context.TaskAssignments.FindAsync(taskId);
            if (task != null && task.Status != TaskStatus.Completed)
            {
                task.Status = TaskStatus.Cancelled;
                task.CancellationReason = reason;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> HasActiveTasksAsync(int groundTeamId)
        {
            return await _context.TaskAssignments.AnyAsync(ta =>
                ta.GroundTeamId == groundTeamId &&
                (ta.Status == TaskStatus.Accepted || ta.Status == TaskStatus.InProgress));
        }

        public async Task<int> GetCompletedTaskCountAsync(int groundTeamId, DateTime since)
        {
            return await _context.TaskAssignments.CountAsync(ta =>
                ta.GroundTeamId == groundTeamId &&
                ta.Status == TaskStatus.Completed &&
                ta.CompletedAt >= since);
        }
    }
}
