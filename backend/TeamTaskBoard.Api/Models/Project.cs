
namespace TeamTaskBoard.Api.Models;

public class Project
{
    public int Id { get; set; }

    public int OwnerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation property: the user who owns this project.
    public User Owner { get; set; } = null!;

    // Navigation property: tasks belonging to this project.
    public ICollection<TaskItem> Tasks { get; set; }
        = new List<TaskItem>();
}

