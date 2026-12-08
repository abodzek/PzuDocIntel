using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PzuDocIntel.Api.Contracts;
using PzuDocIntel.Domain.Entities;
using PzuDocIntel.Infrastructure.Persistence;

namespace PzuDocIntel.Api.Controllers;

[ApiController]
[Route("api/document-types")]
public class DocumentTypesController(AppDbContext db) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentTypeListItemDto>>> List(CancellationToken cancellationToken)
    {
        var items = await db.DocumentTypes
            .AsNoTracking()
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
    public async Task<ActionResult<DocumentTypeDetailDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.DocumentTypes
            .AsNoTracking()
            .Include(x => x.Schemas)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(entity));
    }

    [HttpPost]
    public async Task<ActionResult<DocumentTypeDetailDto>> Create(
        [FromBody] CreateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.DocumentTypes.AnyAsync(x => x.Code == code, cancellationToken))
        {
            return Conflict(new { message = $"Document type code '{code}' already exists." });
        }

        if (!TryNormalizeSchema(request.SchemaJson, out var schemaJson, out var schemaError))
        {
            return BadRequest(new { message = schemaError });
        }

        var now = DateTimeOffset.UtcNow;
        var entity = new DocumentType
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = request.Name.Trim(),
            Description = TrimOrNull(request.Description),
            ClassificationHints = TrimOrNull(request.ClassificationHints),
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
                    Notes = "Initial schema"
                }
            }
        };

        db.DocumentTypes.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(Get), new { id = entity.Id }, MapDetail(entity));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DocumentTypeDetailDto>> Update(
        Guid id,
        [FromBody] UpdateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await db.DocumentTypes
            .Include(x => x.Schemas)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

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
        Guid id,
        [FromBody] SaveSchemaRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await db.DocumentTypes
            .Include(x => x.Schemas)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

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
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.DocumentTypes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.DocumentTypes.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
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

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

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
