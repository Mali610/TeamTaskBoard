
namespace TeamTaskBoard.Api.DTOs;

public class TaskResponseDto
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = "To Do";

    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }

    public string? Assignee { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
