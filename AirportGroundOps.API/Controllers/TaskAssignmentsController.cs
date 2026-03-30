using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AirportGroundOps.Infrastructure.Services;
using AirportGroundOps.API.DTOs.TaskAssignments;
using TaskStatus = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskAssignmentsController : ControllerBase
    {
        private readonly TaskAssignmentService _taskAssignmentService;

        public TaskAssignmentsController(TaskAssignmentService taskAssignmentService)
        {
            _taskAssignmentService = taskAssignmentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskAssignmentListItemResponse>>> GetAll()
        {
            var tasks = await _taskAssignmentService.GetAllAsync();
            var response = tasks.Select(TaskAssignmentListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<TaskAssignmentListItemResponse>>> GetPending()
        {
            var tasks = await _taskAssignmentService.GetPendingTasksAsync();
            var response = tasks.Select(TaskAssignmentListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<TaskAssignmentListItemResponse>>> GetActive()
        {
            var tasks = await _taskAssignmentService.GetActiveTasksAsync();
            var response = tasks.Select(TaskAssignmentListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<TaskAssignmentListItemResponse>>> GetOverdue()
        {
            var tasks = await _taskAssignmentService.GetOverdueTasksAsync();
            var response = tasks.Select(TaskAssignmentListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<TaskAssignmentListItemResponse>>> GetByStatus(TaskStatus status)
        {
            var tasks = await _taskAssignmentService.GetByStatusAsync(status);
            var response = tasks.Select(TaskAssignmentListItemResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("by-flight/{flightId:int}")]
        public async Task<ActionResult<IEnumerable<TaskAssignmentResponse>>> GetByFlight(int flightId)
        {
            var tasks = await _taskAssignmentService.GetByFlightIdAsync(flightId);
            var response = tasks.Select(TaskAssignmentResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("by-team/{groundTeamId:int}")]
        public async Task<ActionResult<IEnumerable<TeamTaskSummaryResponse>>> GetByTeam(int groundTeamId)
        {
            var tasks = await _taskAssignmentService.GetByGroundTeamIdAsync(groundTeamId);
            var response = tasks.Select(TeamTaskSummaryResponse.FromEntity);
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TaskAssignmentDetailResponse>> GetById(int id)
        {
            var task = await _taskAssignmentService.GetByIdAsync(id);
            if (task == null)
                return NotFound();

            return Ok(TaskAssignmentDetailResponse.FromEntity(task));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<ActionResult<TaskAssignmentResponse>> Create(CreateTaskAssignmentRequest request)
        {
            var task = request.ToEntity();
            var created = await _taskAssignmentService.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, TaskAssignmentResponse.FromEntity(created));
        }

        [HttpPost("{id:int}/accept")]
        [Authorize(Roles = "GroundTeam")]
        public async Task<IActionResult> Accept(int id)
        {
            await _taskAssignmentService.AcceptTaskAsync(id);
            return Ok(new { message = "Task accepted successfully" });
        }

        [HttpPost("{id:int}/start")]
        [Authorize(Roles = "GroundTeam")]
        public async Task<IActionResult> Start(int id)
        {
            await _taskAssignmentService.StartTaskAsync(id);
            return Ok(new { message = "Task started successfully" });
        }

        [HttpPost("{id:int}/complete")]
        [Authorize(Roles = "GroundTeam")]
        public async Task<IActionResult> Complete(int id, CompleteTaskRequest request)
        {
            await _taskAssignmentService.CompleteTaskAsync(id, request.Notes);
            return Ok(new { message = "Task completed successfully" });
        }

        [HttpPost("{id:int}/cancel")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Cancel(int id, CancelTaskRequest request)
        {
            await _taskAssignmentService.CancelTaskAsync(id, request.Reason);
            return Ok(new { message = "Task cancelled successfully" });
        }

        [HttpPatch("{id:int}/assign-team")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> AssignTeam(int id, AssignTaskRequest request)
        {
            await _taskAssignmentService.AssignTeamAsync(id, request.GroundTeamId);
            return Ok(new { message = "Team assigned successfully" });
        }
    }
}
