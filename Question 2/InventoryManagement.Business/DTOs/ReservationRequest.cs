using System;

namespace InventoryManagement.Business.DTOs;

public class ReservationRequest
{
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
}
