namespace InventoryManagement.Domain.Enums;

/// <summary>
/// The unit a product is sold by. Shown next to the price, e.g. "$2.99/kg".
/// </summary>
public enum ProductUnit
{
    Piece = 0,
    Kg = 1,
    Liter = 2,
    Dozen = 3
}
