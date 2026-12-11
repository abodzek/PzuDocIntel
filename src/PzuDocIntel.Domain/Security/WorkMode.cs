namespace PzuDocIntel.Domain.Security;

/// <summary>
/// UI work context. Independent from project selection; driven by membership roles.
/// </summary>
public enum WorkMode
{
    Administrator = 1,
    Designer = 2,
    Verifier = 3
}
