using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class KartisBeClickContext : DbContext
{
    public KartisBeClickContext(DbContextOptions<KartisBeClickContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderSeat> OrderSeats { get; set; }

    public virtual DbSet<Seat> Seats { get; set; }

    public virtual DbSet<Zone> Zones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasIndex(e => e.StartDateTime, "IX_Events_StartDateTime");

            entity.Property(e => e.BasePrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StartDateTime).HasPrecision(0);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(e => e.EventId, "IX_Orders_EventId");

            entity.HasIndex(e => e.OrderNumber, "UQ_Orders_OrderNumber").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.OrderNumber).HasMaxLength(20);
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Event).WithMany(p => p.Orders)
                .HasForeignKey(d => d.EventId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Events");
        });

        modelBuilder.Entity<OrderSeat>(entity =>
        {
            entity.HasIndex(e => e.OrderId, "IX_OrderSeats_OrderId");

            entity.HasIndex(e => e.SeatId, "IX_OrderSeats_SeatId");

            entity.HasIndex(e => new { e.EventId, e.SeatId }, "UQ_OrderSeats_Event_Seat").IsUnique();

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Event).WithMany(p => p.OrderSeats)
                .HasForeignKey(d => d.EventId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderSeats_Events");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderSeats)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_OrderSeats_Orders");

            entity.HasOne(d => d.Seat).WithMany(p => p.OrderSeats)
                .HasForeignKey(d => d.SeatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderSeats_Seats");
        });

        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasIndex(e => e.ZoneId, "IX_Seats_ZoneId");

            entity.HasIndex(e => new { e.RowNumber, e.SeatNumber }, "UQ_Seats_Row_Seat").IsUnique();

            entity.HasOne(d => d.Zone).WithMany(p => p.Seats)
                .HasForeignKey(d => d.ZoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seats_Zones");
        });

        modelBuilder.Entity<Zone>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Zones_Name").IsUnique();

            entity.Property(e => e.Color).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PriceMultiplier).HasColumnType("decimal(4, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
