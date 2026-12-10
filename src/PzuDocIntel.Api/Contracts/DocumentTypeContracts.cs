using System.ComponentModel.DataAnnotations;

namespace PzuDocIntel.Api.Contracts;

public record DocumentTypeListItemDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    int? CurrentSchemaVersion,
    DateTimeOffset UpdatedAtUtc);

public record DocumentSchemaDto(
    Guid Id,
    int Version,
    string SchemaJson,
    string? Notes,
    bool IsCurrent,
    DateTimeOffset CreatedAtUtc);

public record DocumentTypeDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string? ClassificationHints,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    IReadOnlyList<DocumentSchemaDto> Schemas);

public class CreateDocumentTypeRequest
{
    [Required, MaxLength(64)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(4000)]
    public string? ClassificationHints { get; set; }

    /// <summary>Optional initial JSON Schema. Defaults to an empty object schema.</summary>
    public string? SchemaJson { get; set; }
}

public class UpdateDocumentTypeRequest
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(4000)]
    public string? ClassificationHints { get; set; }

    public bool IsActive { get; set; } = true;
}

public class SaveSchemaRequest
{
    [Required]
    public string SchemaJson { get; set; } = "{}";

    [MaxLength(2000)]
    public string? Notes { get; set; }

    /// <summary>When true, creates a new version. When false, updates the current draft version in place if possible.</summary>
    public bool CreateNewVersion { get; set; } = true;
}

public class SchemaImportPreviewRequest
{
    [Required]
    public string SchemaJson { get; set; } = "{}";
}

public record SchemaImportPreviewDto(
    string SchemaJson,
    string SuggestedCode,
    string SuggestedName,
    string? SuggestedDescription);

public class ImportDocumentTypeRequest
{
    [Required]
    public string SchemaJson { get; set; } = "{}";

    [Required, MaxLength(64)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(4000)]
    public string? ClassificationHints { get; set; }
}
