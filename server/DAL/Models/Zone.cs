using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Zone
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal PriceMultiplier { get; set; }

    public string Color { get; set; } = null!;

    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
}
