using System;
using Inventory.Data.Models;
using InventoryManagement.Business.Contracts;
using InventoryManagement.Business.DTOs;
using InventoryManagement.Business.Enums;
using InventoryManagement.Domain.IRepositories;

namespace InventoryManagement.Business.Implementations;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _repository;

    public ReservationService(IReservationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReservationResult> ReserveAsync(
        string sku,
        int quantity,
        string idempotencyKey,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(sku) ||
            string.IsNullOrWhiteSpace(idempotencyKey) ||
            quantity <= 0 ||
            sku.Length > 100 ||
            idempotencyKey.Length > 100)
        {
            return new(ReservationStatusEnum.InvalidRequest);
        }

        Reservation reservation = await _repository.ReserveAsync(
            sku, quantity, idempotencyKey, ct);

        if (reservation.Sku != sku ||
            reservation.Quantity != quantity)
        {
            return new(ReservationStatusEnum.IdempotencyConflict);
        }

        if (!reservation.IsSuccessful)
        {
            return new(ReservationStatusEnum.InsufficientStock);
        }

        return new(
            ReservationStatusEnum.Success,
            reservation.Id);
    }
}
