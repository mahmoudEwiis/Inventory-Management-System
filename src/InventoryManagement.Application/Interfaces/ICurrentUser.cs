namespace InventoryManagement.Application.Interfaces;

/// <summary>Who is making the current request. Implemented in Web, from the sign-in cookie.</summary>
public interface ICurrentUser
{
    /// <summary>The display name, or the email when there is none.</summary>
    string Name { get; }
}
