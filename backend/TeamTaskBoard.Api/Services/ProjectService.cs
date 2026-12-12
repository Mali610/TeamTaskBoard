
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

    public async Task<ProjectResponseDto> CreateProjectAsync(
        string firebaseUid,
        string email,
        CreateProjectDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.FirebaseUid == firebaseUid);

        // Auto-register verified Firebase users in MySQL on first use.
        if (user == null)
        {
            user = new User
            {
                FirebaseUid = firebaseUid,
                Email = string.IsNullOrWhiteSpace(email)
                    ? $"{firebaseUid}@firebase.local"
                    : email.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        var project = new Project
        {
            OwnerId = user.Id,
            Name = dto.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description)
                ? null
                : dto.Description.Trim(),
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
