namespace PzuDocIntel.Domain.Entities;

/// <summary>
/// Top-level isolation boundary for documents, schemas, flows and memberships.
/// </summary>
public class Project
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }

    public ICollection<ProjectMembership> Memberships { get; set; } = new List<ProjectMembership>();

    public ICollection<DocumentType> DocumentTypes { get; set; } = new List<DocumentType>();
}
