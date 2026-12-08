using System;

namespace Inventory.Data.Models;

public class Reservation
{
    public Guid Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public string IdempotencyKey { get; set; }
        = string.Empty;

    public bool IsSuccessful { get; set; }

}