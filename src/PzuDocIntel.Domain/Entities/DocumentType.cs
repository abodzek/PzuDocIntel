namespace PzuDocIntel.Domain.Entities;

public class DocumentType
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    /// <summary>Stable technical code used by the processor, e.g. POLISA_OC. Unique within a project.</summary>
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>Hints for the AI classification step (keywords, layout cues, examples).</summary>
    public string? ClassificationHints { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }

    public ICollection<DocumentSchema> Schemas { get; set; } = new List<DocumentSchema>();
}
