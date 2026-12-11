using System.ComponentModel.DataAnnotations;
using PzuDocIntel.Domain.Security;

namespace PzuDocIntel.Api.Contracts;

public record ProjectListItemDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    ProjectRole Roles,
    DateTimeOffset UpdatedAtUtc);

public record ProjectDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    ProjectRole Roles,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);

public record CurrentUserDto(
    Guid Id,
    string Email,
    string DisplayName);

public record SessionDto(
    CurrentUserDto User,
    IReadOnlyList<ProjectListItemDto> Projects);

public class CreateProjectRequest
{
    [Required, MaxLength(64)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }
}

public class UpdateProjectRequest
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
