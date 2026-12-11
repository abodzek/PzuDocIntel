namespace PzuDocIntel.Domain.Security;

/// <summary>
/// Base roles composed as flags — avoid hybrid role cartesian product.
/// </summary>
[Flags]
public enum ProjectRole
{
    None = 0,
    Administrator = 1,
    Designer = 2,
    Verifier = 4
}
