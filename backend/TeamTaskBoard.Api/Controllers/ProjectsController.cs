
using Microsoft.AspNetCore.Mvc;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Interfaces;

namespace TeamTaskBoard.Api.Controllers;

[ApiController]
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
        // Temporary development identity.
        // Replace this with the verified Firebase UID
        // after Firebase authentication is implemented.
        const string firebaseUid = "test-firebase-uid-001";

        var projects = await _projectService.GetProjectsAsync(
            firebaseUid
        );

        return Ok(projects);
    }

    // POST: api/projects
    [HttpPost]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectDto dto)
    {
        // Temporary development identity.
        // Replace this with the verified Firebase UID
        // after Firebase authentication is implemented.
        const string firebaseUid = "test-firebase-uid-001";

        var project = await _projectService.CreateProjectAsync(
            firebaseUid,
            dto
        );

        if (project == null)
        {
            return NotFound(new
            {
                message = "User not found."
            });
        }

        return CreatedAtAction(
            nameof(GetProjects),
            new { id = project.Id },
            project
        );
    }
}
