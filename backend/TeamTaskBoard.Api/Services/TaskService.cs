using Microsoft.EntityFrameworkCore;
using TeamTaskBoard.Api.Data;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Interfaces;
using TeamTaskBoard.Api.Models;

namespace TeamTaskBoard.Api.Services;

public class TaskService : ITaskService
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 50;

    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskResponseDto>?> GetTasksAsync(
        int projectId,
        string firebaseUid,
        string? status,
        string? priority,
        string? search,
        int page,
        int pageSize)
    {
        // Verify the project exists and belongs to the signed-in user.
        var ownsProject = await _context.Projects
            .AnyAsync(p => p.Id == projectId && p.Owner.FirebaseUid == firebaseUid);

        if (!ownsProject)
        {
            return null;
        }

        // Normalize pagination inputs so invalid values cannot break the query.
        var normalizedPage = page < 1 ? 1 : page;
        var normalizedPageSize = pageSize < 1
            ? DefaultPageSize
            : Math.Min(pageSize, MaxPageSize);

        // Build the query step by step (nothing runs in MySQL until ToListAsync).
        IQueryable<TaskItem> query = _context.Tasks
            .AsNoTracking()
            .Where(t => t.ProjectId == projectId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var trimmedStatus = status.Trim();
            query = query.Where(t => t.Status == trimmedStatus);
        }

        if (!string.IsNullOrWhiteSpace(priority))
        {
            var trimmedPriority = priority.Trim();
            query = query.Where(t => t.Priority == trimmedPriority);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var trimmedSearch = search.Trim();
            query = query.Where(t => t.Title.Contains(trimmedSearch));
        }

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(t => new TaskResponseDto
            {
                Id = t.Id,
                ProjectId = t.ProjectId,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                Assignee = t.Assignee,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<TaskResponseDto?> CreateTaskAsync(
        int projectId,
        string firebaseUid,
        CreateTaskDto dto)
    {
        var trimmedTitle = dto.Title.Trim();
        if (trimmedTitle.Length < 2)
        {
            throw new ArgumentException("Task title must be at least 2 characters.");
        }

        var normalizedDueDate = dto.DueDate?.Date;
        if (normalizedDueDate.HasValue && normalizedDueDate.Value < DateTime.UtcNow.Date)
        {
            throw new ArgumentException("Due date cannot be in the past.");
        }

        // Verify the project exists and belongs to the signed-in user.
        var ownsProject = await _context.Projects
            .AnyAsync(p => p.Id == projectId && p.Owner.FirebaseUid == firebaseUid);

        if (!ownsProject)
        {
            return null;
        }

        var task = new TaskItem
        {
            ProjectId = projectId,
            Title = trimmedTitle,
            Description = string.IsNullOrWhiteSpace(dto.Description)
                ? null
                : dto.Description.Trim(),
            Status = dto.Status.Trim(),
            Priority = dto.Priority.Trim(),
            DueDate = normalizedDueDate,
            Assignee = string.IsNullOrWhiteSpace(dto.Assignee)
                ? null
                : dto.Assignee.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return MapToResponseDto(task);
    }

    public async Task<TaskResponseDto?> UpdateTaskAsync(
        int taskId,
        string firebaseUid,
        CreateTaskDto dto)
    {
        var trimmedTitle = dto.Title.Trim();
        if (trimmedTitle.Length < 2)
        {
            throw new ArgumentException("Task title must be at least 2 characters.");
        }

        // Fetch the task only if its parent project belongs to the signed-in user.
        var task = await _context.Tasks
            .FirstOrDefaultAsync(
                t => t.Id == taskId && t.Project.Owner.FirebaseUid == firebaseUid
            );

        if (task == null)
        {
            return null;
        }

        var newDueDate = dto.DueDate?.Date;
        var existingDueDate = task.DueDate?.Date;

        // Reject past due dates only when the user sets a new past date,
        // so existing overdue tasks can still be edited or marked Done.
        if (newDueDate.HasValue
            && newDueDate != existingDueDate
            && newDueDate.Value < DateTime.UtcNow.Date)
        {
            throw new ArgumentException("Due date cannot be in the past.");
        }

        task.Title = trimmedTitle;
        task.Description = string.IsNullOrWhiteSpace(dto.Description)
            ? null
            : dto.Description.Trim();
        task.Status = dto.Status.Trim();
        task.Priority = dto.Priority.Trim();
        task.DueDate = newDueDate;
        task.Assignee = string.IsNullOrWhiteSpace(dto.Assignee)
            ? null
            : dto.Assignee.Trim();

        await _context.SaveChangesAsync();

        return MapToResponseDto(task);
    }

    public async Task<bool> DeleteTaskAsync(
        int taskId,
        string firebaseUid)
    {
        // Fetch the task only if its parent project belongs to the signed-in user.
        var task = await _context.Tasks
            .FirstOrDefaultAsync(
                t => t.Id == taskId && t.Project.Owner.FirebaseUid == firebaseUid
            );

        if (task == null)
        {
            return false;
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }

    private static TaskResponseDto MapToResponseDto(TaskItem task)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            ProjectId = task.ProjectId,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            Assignee = task.Assignee,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
