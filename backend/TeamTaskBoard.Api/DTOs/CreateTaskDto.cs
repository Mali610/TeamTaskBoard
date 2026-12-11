
using System.ComponentModel.DataAnnotations;

namespace TeamTaskBoard.Api.DTOs;

public class CreateTaskDto
{
    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    [RegularExpression(
        "^(To Do|In Progress|Done)$",
        ErrorMessage = "Invalid task status."
    )]
    public string Status { get; set; } = "To Do";

    [Required]
    [RegularExpression(
        "^(Low|Medium|High)$",
        ErrorMessage = "Invalid task priority."
    )]
    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }

    [EmailAddress]
    [StringLength(255)]
    public string? Assignee { get; set; }
}
