namespace PzuDocIntel.Domain.Entities;

public class DocumentSchema
{
    public Guid Id { get; set; }

    public Guid DocumentTypeId { get; set; }

    public DocumentType DocumentType { get; set; } = null!;

    public int Version { get; set; }

    /// <summary>JSON Schema describing the metadata extraction result.</summary>
    public string SchemaJson { get; set; } = "{}";

    public string? Notes { get; set; }

    /// <summary>Only one schema per document type should be current.</summary>
    public bool IsCurrent { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
}
