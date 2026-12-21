namespace InventoryManagement.Domain.Entities;

public class Category
{
    public int Id { get; set; }

    /// <summary>Unique, e.g. "Dairy".</summary>
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
