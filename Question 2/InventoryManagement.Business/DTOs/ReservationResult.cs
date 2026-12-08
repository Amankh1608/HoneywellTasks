using System;
using InventoryManagement.Business.Enums;

namespace InventoryManagement.Business.DTOs;

public record ReservationResult(
    ReservationStatusEnum Status,
    Guid? ReservationId = null
);
