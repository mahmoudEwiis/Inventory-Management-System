namespace InventoryManagement.Application.Models;

public enum SignInOutcome
{
    Succeeded,

    /// <summary>Unknown email or wrong password (deliberately not told apart).</summary>
    Failed,

    /// <summary>Too many wrong passwords; the account is locked for a while.</summary>
    LockedOut,

    /// <summary>The accounts couldn't be read (the database can't be reached or refused the app).</summary>
    Unavailable
}
