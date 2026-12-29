using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class Events
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime StartDateTime { get; set; }

        public decimal MinPrice { get; set; }
        public int AvailableSeats { get; set; }
        public int AvailableAccessibleSeats { get; set; }
        public decimal BasePrice { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}
