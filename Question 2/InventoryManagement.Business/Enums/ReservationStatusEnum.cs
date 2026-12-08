using System;

namespace InventoryManagement.Business.Enums;

public enum ReservationStatusEnum
{
    Success,
    InvalidRequest,
    InsufficientStock,
    IdempotencyConflict
}
