
using Microsoft.EntityFrameworkCore;
using TeamTaskBoard.Api.Data;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Interfaces;
using TeamTaskBoard.Api.Models;

namespace TeamTaskBoard.Api.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProjectResponseDto>> GetProjectsAsync(
        string firebaseUid)
    {
        return await _context.Projects
            .Where(p => p.Owner.FirebaseUid == firebaseUid)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProjectResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<ProjectResponseDto?> CreateProjectAsync(
        string firebaseUid,
        CreateProjectDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.FirebaseUid == firebaseUid);

        // The user must exist in our MySQL database.
        if (user == null)
        {
            return null;
        }

        var project = new Project
        {
            OwnerId = user.Id,
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Projects.Add(project);

        await _context.SaveChangesAsync();

        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt
        };
    }
}
