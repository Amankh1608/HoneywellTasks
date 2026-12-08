using System;
using InventoryManagement.Business.DTOs;

namespace InventoryManagement.Business.Contracts;

public interface IReservationService
{
    Task<ReservationResult> ReserveAsync(string sku, int quantity, string idempotencyKey, CancellationToken ct);
}
