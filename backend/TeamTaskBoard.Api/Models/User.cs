
namespace TeamTaskBoard.Api.Models;

public class User
{
    public int Id { get; set; }

    public string FirebaseUid { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation property: projects owned by this user.
    public ICollection<Project> Projects { get; set; }
        = new List<Project>();
}
