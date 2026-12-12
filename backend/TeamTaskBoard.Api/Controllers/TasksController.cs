using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Extensions;
using TeamTaskBoard.Api.Interfaces;

namespace TeamTaskBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class TasksController : ControllerBase
{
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
        var firebaseUid = User.GetFirebaseUid();
        if (string.IsNullOrEmpty(firebaseUid))
        {
            return Unauthorized(new { error = "Invalid token: missing user ID." });
        }

        var tasks = await _taskService.GetTasksAsync(
            projectId,
            firebaseUid,
            status,
            priority,
            search,
            page,
            pageSize
        );

        if (tasks == null)
        {
            return NotFound(new { error = "Project not found." });
        }

        return Ok(tasks);
    }

    // POST: api/projects/{projectId}/tasks
    [HttpPost("projects/{projectId:int}/tasks")]
    public async Task<IActionResult> CreateTask(
        int projectId,
        [FromBody] CreateTaskDto dto)
    {
        var firebaseUid = User.GetFirebaseUid();
        if (string.IsNullOrEmpty(firebaseUid))
        {
            return Unauthorized(new { error = "Invalid token: missing user ID." });
        }

        try
        {
            var task = await _taskService.CreateTaskAsync(
                projectId,
                firebaseUid,
                dto
            );

            if (task == null)
            {
                return NotFound(new { error = "Project not found." });
            }

            return Created($"/api/tasks/{task.Id}", task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // PUT: api/tasks/{id}
    [HttpPut("tasks/{id:int}")]
    public async Task<IActionResult> UpdateTask(
        int id,
        [FromBody] CreateTaskDto dto)
    {
        var firebaseUid = User.GetFirebaseUid();
        if (string.IsNullOrEmpty(firebaseUid))
        {
            return Unauthorized(new { error = "Invalid token: missing user ID." });
        }

        try
        {
            var task = await _taskService.UpdateTaskAsync(
                id,
                firebaseUid,
                dto
            );

            if (task == null)
            {
                return NotFound(new { error = "Task not found." });
            }

            return Ok(task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // DELETE: api/tasks/{id}
    [HttpDelete("tasks/{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var firebaseUid = User.GetFirebaseUid();
        if (string.IsNullOrEmpty(firebaseUid))
        {
            return Unauthorized(new { error = "Invalid token: missing user ID." });
        }

        var deleted = await _taskService.DeleteTaskAsync(id, firebaseUid);

        if (!deleted)
        {
            return NotFound(new { error = "Task not found." });
        }

        return NoContent();
    }
}
