using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Seat
{
    public int Id { get; set; }

    public int RowNumber { get; set; }

    public int SeatNumber { get; set; }

    public int ZoneId { get; set; }

    public bool IsAccessible { get; set; }

    public virtual ICollection<OrderSeat> OrderSeats { get; set; } = new List<OrderSeat>();

    public virtual Zone Zone { get; set; } = null!;
}
