using Microsoft.EntityFrameworkCore;
using PzuDocIntel.Domain.Security;
using PzuDocIntel.Infrastructure.Persistence;

namespace PzuDocIntel.Api.Security;

public interface IProjectAccessService
{
    Task<ProjectRole?> GetRolesAsync(Guid projectId, CancellationToken cancellationToken);

    /// <summary>True when membership includes the exact role flag.</summary>
    Task<bool> HasRoleAsync(Guid projectId, ProjectRole required, CancellationToken cancellationToken);

    /// <summary>True when membership intersects any of the given role flags.</summary>
    Task<bool> HasAnyRoleAsync(Guid projectId, ProjectRole requiredAny, CancellationToken cancellationToken);
}

public sealed class ProjectAccessService(AppDbContext db, ICurrentUser currentUser) : IProjectAccessService
{
    public async Task<ProjectRole?> GetRolesAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var membership = await db.ProjectMemberships
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ProjectId == projectId && x.UserId == currentUser.UserId,
                cancellationToken);

        return membership?.Roles;
    }

    public async Task<bool> HasRoleAsync(Guid projectId, ProjectRole required, CancellationToken cancellationToken)
    {
        var roles = await GetRolesAsync(projectId, cancellationToken);
        return roles is not null && roles.Value.HasFlag(required);
    }

    public async Task<bool> HasAnyRoleAsync(Guid projectId, ProjectRole requiredAny, CancellationToken cancellationToken)
    {
        var roles = await GetRolesAsync(projectId, cancellationToken);
        return roles is not null && (roles.Value & requiredAny) != 0;
    }
}
