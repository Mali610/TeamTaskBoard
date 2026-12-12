using Microsoft.AspNetCore.Mvc;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Interfaces;

namespace TeamTaskBoard.Api.Controllers;

[ApiController]
[Route("api")]
public class TasksController : ControllerBase
{
    // Temporary development identity.
    // Replace this with the verified Firebase UID
    // after Firebase authentication is implemented.
    private const string TempFirebaseUid = "test-firebase-uid-001";

    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // GET: api/projects/{projectId}/tasks?status=...&priority=...&search=...&page=1&pageSize=20
    [HttpGet("projects/{projectId:int}/tasks")]
    public async Task<IActionResult> GetTasks(
        int projectId,
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var tasks = await _taskService.GetTasksAsync(
            projectId,
            TempFirebaseUid,
            status,
            priority,
            search,
            page,
            pageSize
        );

        if (tasks == null)
        {
            return NotFound(new { message = "Project not found." });
        }

        return Ok(tasks);
    }

    // POST: api/projects/{projectId}/tasks
    [HttpPost("projects/{projectId:int}/tasks")]
    public async Task<IActionResult> CreateTask(
        int projectId,
        [FromBody] CreateTaskDto dto)
    {
        try
        {
            var task = await _taskService.CreateTaskAsync(
                projectId,
                TempFirebaseUid,
                dto
            );

            if (task == null)
            {
                return NotFound(new { message = "Project not found." });
            }

            return Created($"/api/tasks/{task.Id}", task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/tasks/{id}
    [HttpPut("tasks/{id:int}")]
    public async Task<IActionResult> UpdateTask(
        int id,
        [FromBody] CreateTaskDto dto)
    {
        try
        {
            var task = await _taskService.UpdateTaskAsync(
                id,
                TempFirebaseUid,
                dto
            );

            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            return Ok(task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/tasks/{id}
    [HttpDelete("tasks/{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(
            id,
            TempFirebaseUid
        );

        if (!deleted)
        {
            return NotFound(new { message = "Task not found." });
        }

        return NoContent();
    }
}
