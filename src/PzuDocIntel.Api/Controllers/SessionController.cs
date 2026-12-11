using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PzuDocIntel.Api.Contracts;
using PzuDocIntel.Api.Security;
using PzuDocIntel.Infrastructure.Persistence;

namespace PzuDocIntel.Api.Controllers;

[ApiController]
[Route("api/session")]
public class SessionController(AppDbContext db, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<SessionDto>> Get(CancellationToken cancellationToken)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == currentUser.UserId, cancellationToken);

        if (user is null)
        {
            return Unauthorized(new { message = "Current user is not provisioned." });
        }

        var projects = await db.ProjectMemberships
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

        return Ok(new SessionDto(
            new CurrentUserDto(user.Id, user.Email, user.DisplayName),
            projects));
    }
}
