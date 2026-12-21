namespace InventoryManagement.Domain.Entities;

public class Supplier
{
    public int Id { get; set; }

    /// <summary>Unique, e.g. "Fresh Farms Co.".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The person to talk to at the supplier. Optional.</summary>
    public string? ContactName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
