using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PzuDocIntel.Api.Contracts;
using PzuDocIntel.Api.Security;
using PzuDocIntel.Domain.Entities;
using PzuDocIntel.Domain.Security;
using PzuDocIntel.Infrastructure.Persistence;

namespace PzuDocIntel.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:guid}/document-types")]
public partial class DocumentTypesController(AppDbContext db, IProjectAccessService access) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentTypeListItemDto>>> List(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!await access.HasAnyRoleAsync(
                projectId,
                ProjectRole.Designer | ProjectRole.Verifier | ProjectRole.Administrator,
                cancellationToken))
        {
            return NotFound();
        }

        var items = await db.DocumentTypes
            .AsNoTracking()
            .Where(x => x.ProjectId == projectId)
            .OrderBy(x => x.Name)
            .Select(x => new DocumentTypeListItemDto(
                x.Id,
                x.Code,
                x.Name,
                x.IsActive,
                x.Schemas.Where(s => s.IsCurrent).Select(s => (int?)s.Version).FirstOrDefault(),
                x.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DocumentTypeDetailDto>> Get(
        Guid projectId,
        Guid id,
        CancellationToken cancellationToken)
    {
        if (!await CanDesignAsync(projectId, cancellationToken))
        {
            return NotFound();
        }

        var entity = await db.DocumentTypes
            .AsNoTracking()
            .Include(x => x.Schemas)
            .FirstOrDefaultAsync(x => x.Id == id && x.ProjectId == projectId, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(entity));
    }

    [HttpPost]
    public async Task<ActionResult<DocumentTypeDetailDto>> Create(
        Guid projectId,
        [FromBody] CreateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanDesignAsync(projectId, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Insufficient project permissions." });
        }

        if (!TryNormalizeSchema(request.SchemaJson, out var schemaJson, out var schemaError))
        {
            return BadRequest(new { message = schemaError });
        }

        return await CreateInternalAsync(
            projectId,
            request.Code,
            request.Name,
            request.Description,
            request.ClassificationHints,
            schemaJson,
            schemaNotes: "Initial schema",
            cancellationToken);
    }

    [HttpPost("import/preview")]
    public async Task<ActionResult<SchemaImportPreviewDto>> PreviewImport(
        Guid projectId,
        [FromBody] SchemaImportPreviewRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanDesignAsync(projectId, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Insufficient project permissions." });
        }

        if (!TryNormalizeSchema(request.SchemaJson, out var schemaJson, out var schemaError))
        {
            return BadRequest(new { message = schemaError });
        }

        using var document = JsonDocument.Parse(schemaJson);
        var root = document.RootElement;
        var title = ReadStringProperty(root, "title");
        var description = ReadStringProperty(root, "description");
        var id = ReadStringProperty(root, "$id");

        var suggestedName = !string.IsNullOrWhiteSpace(title)
            ? title.Trim()
            : !string.IsNullOrWhiteSpace(id)
                ? DeriveNameFromId(id)
                : "Zaimportowany typ dokumentu";

        var suggestedCode = SuggestCode(title, id);

        return Ok(new SchemaImportPreviewDto(
            schemaJson,
            suggestedCode,
            suggestedName,
            description));
    }

    [HttpPost("import")]
    public async Task<ActionResult<DocumentTypeDetailDto>> Import(
        Guid projectId,
        [FromBody] ImportDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanDesignAsync(projectId, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Insufficient project permissions." });
        }

        if (!TryNormalizeSchema(request.SchemaJson, out var schemaJson, out var schemaError))
        {
            return BadRequest(new { message = schemaError });
        }

        return await CreateInternalAsync(
            projectId,
            request.Code,
            request.Name,
            request.Description,
            request.ClassificationHints,
            schemaJson,
            schemaNotes: "Imported schema",
            cancellationToken);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DocumentTypeDetailDto>> Update(
        Guid projectId,
        Guid id,
        [FromBody] UpdateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanDesignAsync(projectId, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Insufficient project permissions." });
        }

        var entity = await db.DocumentTypes
            .Include(x => x.Schemas)
            .FirstOrDefaultAsync(x => x.Id == id && x.ProjectId == projectId, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        entity.Name = request.Name.Trim();
        entity.Description = TrimOrNull(request.Description);
        entity.ClassificationHints = TrimOrNull(request.ClassificationHints);
        entity.IsActive = request.IsActive;
        entity.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(MapDetail(entity));
    }

    [HttpPost("{id:guid}/schemas")]
    public async Task<ActionResult<DocumentTypeDetailDto>> SaveSchema(
        Guid projectId,
        Guid id,
        [FromBody] SaveSchemaRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanDesignAsync(projectId, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Insufficient project permissions." });
        }

        var entity = await db.DocumentTypes
            .Include(x => x.Schemas)
            .FirstOrDefaultAsync(x => x.Id == id && x.ProjectId == projectId, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        if (!TryNormalizeSchema(request.SchemaJson, out var schemaJson, out var schemaError))
        {
            return BadRequest(new { message = schemaError });
        }

        var now = DateTimeOffset.UtcNow;

        if (request.CreateNewVersion || entity.Schemas.Count == 0)
        {
            foreach (var existing in entity.Schemas.Where(s => s.IsCurrent))
            {
                existing.IsCurrent = false;
            }

            var nextVersion = entity.Schemas.Count == 0 ? 1 : entity.Schemas.Max(s => s.Version) + 1;
            entity.Schemas.Add(new DocumentSchema
            {
                Id = Guid.NewGuid(),
                DocumentTypeId = entity.Id,
                Version = nextVersion,
                SchemaJson = schemaJson,
                Notes = TrimOrNull(request.Notes),
                IsCurrent = true,
                CreatedAtUtc = now
            });
        }
        else
        {
            var current = entity.Schemas.Single(s => s.IsCurrent);
            current.SchemaJson = schemaJson;
            current.Notes = TrimOrNull(request.Notes);
        }

        entity.UpdatedAtUtc = now;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(MapDetail(entity));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid projectId, Guid id, CancellationToken cancellationToken)
    {
        if (!await CanDesignAsync(projectId, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Insufficient project permissions." });
        }

        var entity = await db.DocumentTypes
            .FirstOrDefaultAsync(x => x.Id == id && x.ProjectId == projectId, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.DocumentTypes.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<bool> CanDesignAsync(Guid projectId, CancellationToken cancellationToken) =>
        await access.HasAnyRoleAsync(
            projectId,
            ProjectRole.Designer | ProjectRole.Administrator,
            cancellationToken);

    private async Task<ActionResult<DocumentTypeDetailDto>> CreateInternalAsync(
        Guid projectId,
        string codeRaw,
        string nameRaw,
        string? description,
        string? classificationHints,
        string schemaJson,
        string schemaNotes,
        CancellationToken cancellationToken)
    {
        if (!await db.Projects.AnyAsync(x => x.Id == projectId, cancellationToken))
        {
            return NotFound();
        }

        var code = codeRaw.Trim().ToUpperInvariant();
        if (await db.DocumentTypes.AnyAsync(x => x.ProjectId == projectId && x.Code == code, cancellationToken))
        {
            return Conflict(new { message = $"Document type code '{code}' already exists in this project." });
        }

        var now = DateTimeOffset.UtcNow;
        var entity = new DocumentType
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Code = code,
            Name = nameRaw.Trim(),
            Description = TrimOrNull(description),
            ClassificationHints = TrimOrNull(classificationHints),
            IsActive = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Schemas =
            {
                new DocumentSchema
                {
                    Id = Guid.NewGuid(),
                    Version = 1,
                    SchemaJson = schemaJson,
                    IsCurrent = true,
                    CreatedAtUtc = now,
                    Notes = schemaNotes
                }
            }
        };

        db.DocumentTypes.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(Get),
            new { projectId, id = entity.Id },
            MapDetail(entity));
    }

    private static DocumentTypeDetailDto MapDetail(DocumentType entity) =>
        new(
            entity.Id,
            entity.Code,
            entity.Name,
            entity.Description,
            entity.ClassificationHints,
            entity.IsActive,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc,
            entity.Schemas
                .OrderByDescending(s => s.Version)
                .Select(s => new DocumentSchemaDto(
                    s.Id,
                    s.Version,
                    s.SchemaJson,
                    s.Notes,
                    s.IsCurrent,
                    s.CreatedAtUtc))
                .ToList());

    private static bool TryNormalizeSchema(string? raw, out string schemaJson, out string? error)
    {
        schemaJson = DefaultSchema;
        error = null;

        var input = string.IsNullOrWhiteSpace(raw) ? DefaultSchema : raw.Trim();

        try
        {
            using var document = JsonDocument.Parse(input);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                error = "JSON Schema must be a JSON object.";
                return false;
            }

            schemaJson = JsonSerializer.Serialize(document.RootElement, JsonOptions);
            return true;
        }
        catch (JsonException ex)
        {
            error = $"Invalid JSON: {ex.Message}";
            return false;
        }
    }

    private static string? ReadStringProperty(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return value.GetString();
    }

    private static string SuggestCode(string? title, string? id)
    {
        var source = !string.IsNullOrWhiteSpace(title)
            ? title
            : !string.IsNullOrWhiteSpace(id)
                ? DeriveNameFromId(id)
                : "IMPORTED_TYPE";

        var cleaned = CodeSanitizeRegex().Replace(source.ToUpperInvariant(), "_").Trim('_');
        if (string.IsNullOrWhiteSpace(cleaned))
        {
            cleaned = "IMPORTED_TYPE";
        }

        return cleaned.Length <= 64 ? cleaned : cleaned[..64].TrimEnd('_');
    }

    private static string DeriveNameFromId(string id)
    {
        var value = id.Trim();
        var slash = value.LastIndexOf('/');
        var hash = value.LastIndexOf('#');
        var cut = Math.Max(slash, hash);
        if (cut >= 0 && cut < value.Length - 1)
        {
            value = value[(cut + 1)..];
        }

        return value.Replace('_', ' ').Replace('-', ' ').Trim();
    }

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    [GeneratedRegex(@"[^A-Z0-9]+")]
    private static partial Regex CodeSanitizeRegex();

    private const string DefaultSchema =
        """
        {
          "$schema": "https://json-schema.org/draft/2020-12/schema",
          "type": "object",
          "properties": {},
          "additionalProperties": false
        }
        """;
}
