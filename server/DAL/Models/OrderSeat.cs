using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class OrderSeat
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int EventId { get; set; }

    public int SeatId { get; set; }

    public decimal Price { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;

    public virtual Seat Seat { get; set; } = null!;
}
