using Microsoft.EntityFrameworkCore;
using TeamTaskBoard.Api.Data;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Models;
using TeamTaskBoard.Api.Services;

namespace TeamTaskBoard.Api.Tests;

public class TaskServiceTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task<(User ownerA, User ownerB, Project projectA)> SeedUsersAndProjectAsync(
        AppDbContext context)
    {
        var ownerA = new User
        {
            FirebaseUid = "uid-amal",
            Email = "amal@example.com",
            CreatedAt = DateTime.UtcNow
        };
        var ownerB = new User
        {
            FirebaseUid = "uid-kasun",
            Email = "kasun@example.com",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(ownerA, ownerB);
        await context.SaveChangesAsync();

        var projectA = new Project
        {
            OwnerId = ownerA.Id,
            Name = "Amal's Project",
            CreatedAt = DateTime.UtcNow
        };

        context.Projects.Add(projectA);
        await context.SaveChangesAsync();

        return (ownerA, ownerB, projectA);
    }

    [Fact]
    public async Task CreateTaskAsync_RejectsPastDueDate()
    {
        using var context = CreateInMemoryContext();
        var (ownerA, _, projectA) = await SeedUsersAndProjectAsync(context);
        var service = new TaskService(context);

        var dto = new CreateTaskDto
        {
            Title = "Overdue task",
            Status = "To Do",
            Priority = "High",
            DueDate = DateTime.UtcNow.Date.AddDays(-1)
        };

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateTaskAsync(projectA.Id, ownerA.FirebaseUid, dto)
        );
    }

    [Fact]
    public async Task GetTasksAsync_ReturnsNull_WhenUserDoesNotOwnProject()
    {
        using var context = CreateInMemoryContext();
        var (_, ownerB, projectA) = await SeedUsersAndProjectAsync(context);
        var service = new TaskService(context);

        var result = await service.GetTasksAsync(
            projectA.Id,
            ownerB.FirebaseUid,
            status: null,
            priority: null,
            search: null,
            page: 1,
            pageSize: 20
        );

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskAsync_ReturnsNull_WhenUserDoesNotOwnTask()
    {
        using var context = CreateInMemoryContext();
        var (_, ownerB, projectA) = await SeedUsersAndProjectAsync(context);

        var task = new TaskItem
        {
            ProjectId = projectA.Id,
            Title = "Private task",
            Status = "To Do",
            Priority = "Medium",
            CreatedAt = DateTime.UtcNow
        };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        var service = new TaskService(context);

        var result = await service.UpdateTaskAsync(
            task.Id,
            ownerB.FirebaseUid,
            new CreateTaskDto
            {
                Title = "Tampered title",
                Status = "Done",
                Priority = "Low"
            }
        );

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskAsync_AllowsMarkingOverdueTaskAsDone_WhenDueDateUnchanged()
    {
        using var context = CreateInMemoryContext();
        var (ownerA, _, projectA) = await SeedUsersAndProjectAsync(context);
        var pastDate = DateTime.UtcNow.Date.AddDays(-3);

        var task = new TaskItem
        {
            ProjectId = projectA.Id,
            Title = "Existing overdue task",
            Status = "In Progress",
            Priority = "High",
            DueDate = pastDate,
            CreatedAt = DateTime.UtcNow
        };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        var service = new TaskService(context);

        var updated = await service.UpdateTaskAsync(
            task.Id,
            ownerA.FirebaseUid,
            new CreateTaskDto
            {
                Title = "Existing overdue task",
                Status = "Done",
                Priority = "High",
                DueDate = pastDate
            }
        );

        Assert.NotNull(updated);
        Assert.Equal("Done", updated.Status);
    }

    [Fact]
    public async Task GetTasksAsync_FiltersByPriorityAndTitleSearch()
    {
        using var context = CreateInMemoryContext();
        var (ownerA, _, projectA) = await SeedUsersAndProjectAsync(context);

        context.Tasks.AddRange(
            new TaskItem
            {
                ProjectId = projectA.Id,
                Title = "Fix login bug",
                Status = "To Do",
                Priority = "High",
                CreatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                ProjectId = projectA.Id,
                Title = "Update login button color",
                Status = "To Do",
                Priority = "Low",
                CreatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                ProjectId = projectA.Id,
                Title = "Deploy database backup",
                Status = "To Do",
                Priority = "High",
                CreatedAt = DateTime.UtcNow
            }
        );
        await context.SaveChangesAsync();

        var service = new TaskService(context);

        var result = await service.GetTasksAsync(
            projectA.Id,
            ownerA.FirebaseUid,
            status: null,
            priority: "High",
            search: "login",
            page: 1,
            pageSize: 20
        );

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Fix login bug", result[0].Title);
    }
}
