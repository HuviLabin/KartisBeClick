using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Event
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime StartDateTime { get; set; }

    public decimal BasePrice { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<OrderSeat> OrderSeats { get; set; } = new List<OrderSeat>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
