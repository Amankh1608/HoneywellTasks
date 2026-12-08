using System;
using Inventory.Data.Models;

namespace InventoryManagement.Domain.IRepositories;

public interface IReservationRepository
{
    Task<Reservation> ReserveAsync(
        string sku,
        int quantity,
        string idempotencyKey,
        CancellationToken ct);
}
