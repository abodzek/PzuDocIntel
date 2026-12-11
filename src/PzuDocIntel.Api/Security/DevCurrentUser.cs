using PzuDocIntel.Infrastructure.Persistence;

namespace PzuDocIntel.Api.Security;

/// <summary>
/// Development identity stub. Replace with real auth later; keep the same ICurrentUser surface.
/// </summary>
public interface ICurrentUser
{
    Guid UserId { get; }
}

public sealed class DevCurrentUser : ICurrentUser
{
    public Guid UserId => DevDataSeeder.DefaultUserId;
}
