using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PzuDocIntel.Api.Contracts;
using PzuDocIntel.Api.Security;
using PzuDocIntel.Domain.Entities;
using PzuDocIntel.Domain.Security;
using PzuDocIntel.Infrastructure.Persistence;

namespace PzuDocIntel.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController(AppDbContext db, ICurrentUser currentUser, IProjectAccessService access)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectListItemDto>>> List(CancellationToken cancellationToken)
    {
        var items = await db.ProjectMemberships
            .AsNoTracking()
            .Where(x => x.UserId == currentUser.UserId)
            .OrderBy(x => x.Project.Name)
            .Select(x => new ProjectListItemDto(
                x.Project.Id,
                x.Project.Code,
                x.Project.Name,
                x.Project.IsActive,
                x.Roles,
                x.Project.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("{projectId:guid}")]
    public async Task<ActionResult<ProjectDetailDto>> Get(Guid projectId, CancellationToken cancellationToken)
    {
        var roles = await access.GetRolesAsync(projectId, cancellationToken);
        if (roles is null)
        {
            return NotFound();
        }

        var project = await db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == projectId, cancellationToken);

        if (project is null)
        {
            return NotFound();
        }

        return Ok(MapDetail(project, roles.Value));
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDetailDto>> Create(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.Projects.AnyAsync(x => x.Code == code, cancellationToken))
        {
            return Conflict(new { message = $"Project code '{code}' already exists." });
        }

        var now = DateTimeOffset.UtcNow;
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = request.Name.Trim(),
            Description = TrimOrNull(request.Description),
            IsActive = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        var roles = ProjectRole.Administrator | ProjectRole.Designer | ProjectRole.Verifier;
        db.Projects.Add(project);
        db.ProjectMemberships.Add(new ProjectMembership
        {
            Id = Guid.NewGuid(),
            ProjectId = project.Id,
            UserId = currentUser.UserId,
            Roles = roles,
            CreatedAtUtc = now
        });

        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { projectId = project.Id }, MapDetail(project, roles));
    }

    [HttpPut("{projectId:guid}")]
    public async Task<ActionResult<ProjectDetailDto>> Update(
        Guid projectId,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        if (!await access.HasRoleAsync(projectId, ProjectRole.Administrator, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Administrator role required." });
        }

        var project = await db.Projects.FirstOrDefaultAsync(x => x.Id == projectId, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        project.Name = request.Name.Trim();
        project.Description = TrimOrNull(request.Description);
        project.IsActive = request.IsActive;
        project.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        var roles = await access.GetRolesAsync(projectId, cancellationToken) ?? ProjectRole.None;
        return Ok(MapDetail(project, roles));
    }

    private static ProjectDetailDto MapDetail(Project project, ProjectRole roles) =>
        new(
            project.Id,
            project.Code,
            project.Name,
            project.Description,
            project.IsActive,
            roles,
            project.CreatedAtUtc,
            project.UpdatedAtUtc);

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
