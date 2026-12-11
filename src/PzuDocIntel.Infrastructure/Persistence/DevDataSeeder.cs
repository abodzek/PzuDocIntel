using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PzuDocIntel.Domain.Entities;
using PzuDocIntel.Domain.Security;

namespace PzuDocIntel.Infrastructure.Persistence;

public static class DevDataSeeder
{
    public static readonly Guid DefaultUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DefaultProjectId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static async Task SeedAsync(AppDbContext db, ILogger logger, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == DefaultUserId, cancellationToken);
        if (user is null)
        {
            user = new AppUser
            {
                Id = DefaultUserId,
                Email = "admin@docintel.local",
                DisplayName = "Dev Admin",
                IsActive = true,
                CreatedAtUtc = now
            };
            db.Users.Add(user);
            logger.LogInformation("Seeded default user {Email}", user.Email);
        }

        var project = await db.Projects.FirstOrDefaultAsync(x => x.Id == DefaultProjectId, cancellationToken);
        if (project is null)
        {
            project = new Project
            {
                Id = DefaultProjectId,
                Code = "DEFAULT",
                Name = "Projekt domyślny",
                Description = "Sandbox utworzony automatycznie w trybie Development.",
                IsActive = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };
            db.Projects.Add(project);
            logger.LogInformation("Seeded default project {Code}", project.Code);
        }

        var membership = await db.ProjectMemberships
            .FirstOrDefaultAsync(x => x.ProjectId == DefaultProjectId && x.UserId == DefaultUserId, cancellationToken);
        if (membership is null)
        {
            db.ProjectMemberships.Add(new ProjectMembership
            {
                Id = Guid.NewGuid(),
                ProjectId = DefaultProjectId,
                UserId = DefaultUserId,
                Roles = ProjectRole.Administrator | ProjectRole.Designer | ProjectRole.Verifier,
                CreatedAtUtc = now
            });
            logger.LogInformation("Seeded default membership with all base roles");
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
