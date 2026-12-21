using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces;

public interface ISupplierService
{
    /// <summary>All suppliers, by name, each with its product count.</summary>
    Task<IReadOnlyList<SupplierSummary>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The supplier, or null if no supplier has this id.</returns>
    Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>True if another supplier already has this name (case-insensitive).</summary>
    Task<bool> IsNameTakenAsync(string name, int? exceptSupplierId = null, CancellationToken cancellationToken = default);

    Task AddAsync(Supplier supplier, CancellationToken cancellationToken = default);

    /// <returns>False if no supplier has this id.</returns>
    Task<bool> UpdateAsync(Supplier supplier, CancellationToken cancellationToken = default);

    /// <summary>Refuses (InUse) while any product comes from the supplier.</summary>
    Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
