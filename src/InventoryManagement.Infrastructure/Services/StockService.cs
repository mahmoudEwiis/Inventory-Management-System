using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Services;

public class StockService : IStockService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public StockService(ApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<StockChangeResult> AdjustAsync(StockAdjustment adjustment, CancellationToken cancellationToken = default)
    {
        if (!adjustment.Reason.CanBePicked() || adjustment.Quantity < 0)
        {
            throw new ArgumentException("Not an adjustment a person can make.", nameof(adjustment));
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var product = await LockProductAsync(adjustment.ProductId, cancellationToken);
        if (product is null)
        {
            return new StockChangeResult(StockChangeStatus.NotFound);
        }

        if (adjustment.Reason == StockReason.Count && adjustment.ExpectedQuantity != product.Quantity)
        {
            return new StockChangeResult(StockChangeStatus.QuantityChanged, product.Quantity);
        }

        var change = adjustment.Reason == StockReason.Count ? adjustment.Quantity - product.Quantity
            : StockReasons.Removing.Contains(adjustment.Reason) ? -adjustment.Quantity
            : adjustment.Quantity;

        return await ApplyAsync(product, new StockMovement
        {
            Reason = adjustment.Reason,
            Change = change,
            Reference = adjustment.Reference,
            Note = adjustment.Note
        }, cancellationToken);
    }

    public async Task<StockChangeResult> ReverseAsync(int movementId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var original = await _db.StockMovements
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == movementId, cancellationToken);

        var product = original?.ProductId is { } productId
            ? await LockProductAsync(productId, cancellationToken)
            : null;
        if (original is null || product is null)
        {
            return new StockChangeResult(StockChangeStatus.NotFound);
        }

        // Checked after locking the product, so two clicks can't both get through.
        if (original.Reason == StockReason.Reversal
            || original.Change == 0
            || await _db.StockMovements.AnyAsync(m => m.ReversesId == movementId, cancellationToken))
        {
            return new StockChangeResult(StockChangeStatus.CannotReverse, product.Quantity);
        }

        return await ApplyAsync(product, new StockMovement
        {
            Reason = StockReason.Reversal,
            Change = -original.Change,
            Reference = original.Reference,
            ReversesId = original.Id
        }, cancellationToken);
    }

    public async Task<StockHistoryPage> GetHistoryAsync(
        StockHistoryFilter filter, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var movements = Matching(filter);

        var total = await movements.CountAsync(cancellationToken);
        var pageCount = Math.Max(1, (total + pageSize - 1) / pageSize);
        page = Math.Clamp(page, 1, pageCount);

        var rows = await ToRows(movements.OrderByDescending(m => m.Id).Skip((page - 1) * pageSize).Take(pageSize))
            .ToListAsync(cancellationToken);

        return new StockHistoryPage(rows, total, page, pageCount);
    }

    public async Task<IReadOnlyList<StockMovementRow>> GetAllHistoryAsync(
        StockHistoryFilter filter, CancellationToken cancellationToken = default)
    {
        return await ToRows(Matching(filter).OrderByDescending(m => m.Id)).ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Reads the product and keeps others from changing its stock until the transaction
    /// ends (UPDLOCK). Without it, two sales at once could both read 10 and both save 9.
    /// </summary>
    private Task<Product?> LockProductAsync(int id, CancellationToken cancellationToken) =>
        _db.Products
            .FromSql($"SELECT * FROM Products WITH (UPDLOCK, ROWLOCK) WHERE Id = {id}")
            .FirstOrDefaultAsync(cancellationToken);

    /// <summary>Saves the new quantity and the movement, and commits. Anything else rolls back.</summary>
    private async Task<StockChangeResult> ApplyAsync(Product product, StockMovement movement, CancellationToken cancellationToken)
    {
        // long: a huge input can't wrap around.
        var balance = (long)product.Quantity + movement.Change;
        if (balance < 0)
        {
            return new StockChangeResult(StockChangeStatus.NotEnoughStock, product.Quantity);
        }

        if (balance > Product.MaxQuantity)
        {
            return new StockChangeResult(StockChangeStatus.TooMuchStock, product.Quantity);
        }

        product.Quantity = (int)balance;

        movement.ProductId = product.Id;
        movement.ProductName = product.Name;
        movement.ProductSku = product.Sku;
        movement.BalanceAfter = product.Quantity;
        movement.CreatedAt = DateTime.UtcNow;
        movement.CreatedBy = _currentUser.Name;
        _db.StockMovements.Add(movement);

        await _db.SaveChangesAsync(cancellationToken);
        await _db.Database.CommitTransactionAsync(cancellationToken);
        return new StockChangeResult(StockChangeStatus.Done, product.Quantity);
    }

    private IQueryable<StockMovement> Matching(StockHistoryFilter filter)
    {
        var movements = _db.StockMovements.AsNoTracking();

        if (filter.FromUtc is { } from)
        {
            movements = movements.Where(m => m.CreatedAt >= from);
        }

        if (filter.ToUtc is { } to)
        {
            movements = movements.Where(m => m.CreatedAt < to);
        }

        if (filter.Reason is { } reason)
        {
            movements = movements.Where(m => m.Reason == reason);
        }

        if (filter.ProductId is { } productId)
        {
            movements = movements.Where(m => m.ProductId == productId);
        }

        foreach (var term in filter.Terms)
        {
            // The product's name today, and the one it had: both find it.
            movements = movements.Where(m =>
                m.ProductName.Contains(term)
                || m.ProductSku!.Contains(term)
                || m.Product!.Name.Contains(term)
                || m.Product.Sku!.Contains(term)
                || m.Reference!.Contains(term)
                || m.Note!.Contains(term)
                || m.CreatedBy.Contains(term));
        }

        return movements;
    }

    private IQueryable<StockMovementRow> ToRows(IQueryable<StockMovement> movements) =>
        movements.Select(m => new StockMovementRow(
            m.Id,
            m.CreatedAt,
            m.ProductId,
            m.Product == null ? m.ProductName : m.Product.Name,
            m.Product == null ? m.ProductSku : m.Product.Sku,
            m.Reason,
            m.Change,
            m.BalanceAfter,
            m.Reference,
            m.Note,
            m.CreatedBy,
            m.ReversesId,
            _db.StockMovements.Any(r => r.ReversesId == m.Id)));
}
