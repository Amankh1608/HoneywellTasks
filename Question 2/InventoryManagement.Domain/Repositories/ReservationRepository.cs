using Microsoft.EntityFrameworkCore;
using InventoryManagement.Domain.IRepositories;
using InventoryManagement.Domain;
using Inventory.Data.Models;

public class ReservationRepository : IReservationRepository
{
    private readonly IDbContextFactory<InventoryDbContext> _factory;

    public ReservationRepository(
        IDbContextFactory<InventoryDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Reservation> ReserveAsync(
        string sku,
        int quantity,
        string idempotencyKey,
        CancellationToken ct)
    {
        await using var db =
            await _factory.CreateDbContextAsync(ct);

        var existing = await db.Reservations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.IdempotencyKey == idempotencyKey, ct);

        if (existing != null)
            return existing;

        await using var transaction =
            await db.Database.BeginTransactionAsync(ct);

        try
        {
            int updated = await db.Items
                .Where(x => x.SKU == sku &&
                            x.Quantity >= quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    x => x.Quantity,
                    x => x.Quantity - quantity), ct);

            Reservation reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                Sku = sku,
                Quantity = quantity,
                IdempotencyKey = idempotencyKey,
                IsSuccessful = updated == 1
            };

            db.Reservations.Add(reservation);

            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return reservation;
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            await using var readDb =
                await _factory.CreateDbContextAsync(ct);

            Reservation? reservation = await readDb.Reservations
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.IdempotencyKey == idempotencyKey, ct);

            if (reservation == null)
                throw;

            return reservation;
        }
    }
}