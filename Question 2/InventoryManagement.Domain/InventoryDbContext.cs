using System;
using Inventory.Data.Models;
using InventoryManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Domain;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(
        DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items
        => Set<Item>();

    public DbSet<Reservation> Reservations
        => Set<Reservation>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(x => x.SKU);

            entity.Property(x => x.SKU)
                .HasMaxLength(100);

            entity.ToTable("Inventories", table =>
                table.HasCheckConstraint(
                    "CK_Inventory_Quantity",
                    "Quantity >= 0"));
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Sku)
                .HasMaxLength(100);

            entity.Property(x => x.IdempotencyKey)
                .HasMaxLength(100);

            entity.HasIndex(x => x.IdempotencyKey)
                .IsUnique();
        });
    }
}
