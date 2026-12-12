using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Extensions;
using TeamTaskBoard.Api.Interfaces;

namespace TeamTaskBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    // GET: api/projects
    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var firebaseUid = User.GetFirebaseUid();
        if (string.IsNullOrEmpty(firebaseUid))
        {
            return Unauthorized(new { error = "Invalid token: missing user ID." });
        }

        var projects = await _projectService.GetProjectsAsync(firebaseUid);

        return Ok(projects);
    }

    // POST: api/projects
    [HttpPost]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectDto dto)
    {
        var firebaseUid = User.GetFirebaseUid();
        if (string.IsNullOrEmpty(firebaseUid))
        {
            return Unauthorized(new { error = "Invalid token: missing user ID." });
        }

        var email = User.GetEmail();

        var project = await _projectService.CreateProjectAsync(
            firebaseUid,
            email,
            dto
        );

        return Created($"/api/projects/{project.Id}", project);
    }
}
