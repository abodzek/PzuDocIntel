namespace PzuDocIntel.Domain.Entities;

/// <summary>
/// Application user. Authentication provider can be swapped later; identity is stable by Id.
/// </summary>
public class AppUser
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<ProjectMembership> Memberships { get; set; } = new List<ProjectMembership>();
}
