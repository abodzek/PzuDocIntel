using PzuDocIntel.Domain.Security;

namespace PzuDocIntel.Domain.Entities;

/// <summary>
/// Composes base roles as flags for a user within a single project.
/// </summary>
public class ProjectMembership
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    public Guid UserId { get; set; }

    public AppUser User { get; set; } = null!;

    public ProjectRole Roles { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
}
