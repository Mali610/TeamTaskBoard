
using System.ComponentModel.DataAnnotations;

namespace TeamTaskBoard.Api.DTOs;

public class CreateProjectDto
{
    [Required(ErrorMessage = "Project name is required.")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }
}
