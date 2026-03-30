using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Repositories;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.Infrastructure.Services
{
    public class TaskAssignmentService
    {
        private readonly TaskAssignmentRepository _repository;
        private readonly FlightRepository _flightRepository;
        private readonly GroundTeamRepository _groundTeamRepository;

        public TaskAssignmentService(
            TaskAssignmentRepository repository,
            FlightRepository flightRepository,
            GroundTeamRepository groundTeamRepository)
        {
            _repository = repository;
            _flightRepository = flightRepository;
            _groundTeamRepository = groundTeamRepository;
        }

        public async Task<TaskAssignment?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TaskAssignment>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetByFlightIdAsync(int flightId)
        {
            return await _repository.GetByFlightAsync(flightId);
        }

        public async Task<IEnumerable<TaskAssignment>> GetByGroundTeamIdAsync(int groundTeamId)
        {
            return await _repository.GetByGroundTeamAsync(groundTeamId);
        }

        public async Task<IEnumerable<TaskAssignment>> GetByStatusAsync(TaskStatus status)
        {
            return await _repository.GetByStatusAsync(status);
        }

        public async Task<IEnumerable<TaskAssignment>> GetPendingTasksAsync()
        {
            return await _repository.GetPendingTasksAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetActiveTasksAsync()
        {
            return await _repository.GetInProgressTasksAsync();
        }

        public async Task<IEnumerable<TaskAssignment>> GetOverdueTasksAsync()
        {
            var allTasks = await _repository.GetAllAsync();
            return allTasks.Where(t => t.Flight != null && 
                                       t.Flight.ScheduledDeparture < DateTime.UtcNow && 
                                       t.Status != TaskStatus.Completed && 
                                       t.Status != TaskStatus.Cancelled);
        }

        public async Task<TaskAssignment> CreateAsync(TaskAssignment task)
        {
            var flight = await _flightRepository.GetByIdAsync(task.FlightId);
            if (flight == null)
                throw new InvalidOperationException("Flight not found");

            var team = await _groundTeamRepository.GetByIdAsync(task.GroundTeamId);
            if (team == null)
                throw new InvalidOperationException("Ground team not found");

            if (!team.IsActive)
                throw new InvalidOperationException("Cannot assign task to inactive team");

            var validStatuses = new[] { FlightStatus.AtGate, FlightStatus.DisembarkingPassengers, FlightStatus.BoardingPassengers, FlightStatus.PreparingForDeparture };
            if (!validStatuses.Contains(flight.Status))
                throw new InvalidOperationException("Cannot assign task: flight is not at gate or preparing for departure");

            return await _repository.AddAsync(task);
        }

        public async Task AcceptTaskAsync(int taskId)
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                throw new InvalidOperationException("Task not found");

            if (task.Status != TaskStatus.Pending)
                throw new InvalidOperationException("Only pending tasks can be accepted");

            await _repository.AcceptTaskAsync(taskId);
        }

        public async Task StartTaskAsync(int taskId)
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                throw new InvalidOperationException("Task not found");

            if (task.Status != TaskStatus.Accepted && task.Status != TaskStatus.Pending)
                throw new InvalidOperationException("Only pending or accepted tasks can be started");

            await _repository.StartTaskAsync(taskId);
        }

        public async Task CompleteTaskAsync(int taskId, string? notes = null)
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                throw new InvalidOperationException("Task not found");

            if (task.Status != TaskStatus.InProgress)
                throw new InvalidOperationException("Only in-progress tasks can be completed");

            await _repository.CompleteTaskAsync(taskId, notes);

            await CheckAndUpdateFlightStatusAsync(task.FlightId);
        }

        public async Task CancelTaskAsync(int taskId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Cancellation reason is required");

            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                throw new InvalidOperationException("Task not found");

            if (task.Status == TaskStatus.Completed || task.Status == TaskStatus.Cancelled)
                throw new InvalidOperationException("Cannot cancel a completed or already cancelled task");

            await _repository.CancelTaskAsync(taskId, reason);
        }

        public async Task AssignTeamAsync(int taskId, int groundTeamId)
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                throw new InvalidOperationException("Task not found");

            var team = await _groundTeamRepository.GetByIdAsync(groundTeamId);
            if (team == null)
                throw new InvalidOperationException("Ground team not found");

            if (!team.IsActive)
                throw new InvalidOperationException("Cannot assign to inactive team");

            var hasActiveTasks = await _repository.HasActiveTasksAsync(groundTeamId);
            if (hasActiveTasks)
                throw new InvalidOperationException("Team already has an active task");

            task.GroundTeamId = groundTeamId;
            await _repository.UpdateAsync(task);
        }

        public async Task<bool> HasActiveTasksAsync(int groundTeamId)
        {
            return await _repository.HasActiveTasksAsync(groundTeamId);
        }

        public async Task<int> GetCompletedTaskCountAsync(int groundTeamId, DateTime date)
        {
            return await _repository.GetCompletedTaskCountAsync(groundTeamId, date);
        }

        private async Task CheckAndUpdateFlightStatusAsync(int flightId)
        {
            var flight = await _flightRepository.GetByIdAsync(flightId);
            if (flight == null) return;

            var tasks = await _repository.GetByFlightAsync(flightId);
            var totalTasks = tasks.Count();
            var completedTasks = tasks.Count(t => t.Status == TaskStatus.Completed);

            if (totalTasks > 0 && completedTasks == totalTasks && flight.Status == FlightStatus.PreparingForDeparture)
            {
                await _flightRepository.UpdateStatusAsync(flightId, FlightStatus.ReadyForPushback);
            }
        }
    }
}
