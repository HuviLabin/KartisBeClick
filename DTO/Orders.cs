using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class Orders
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; } = null!;

        public int EventId { get; set; }
        public string? EventTitle { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public bool NeedsAccessibility { get; set; }

        public bool TermsAccepted { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime EventStartDateTime { get; set; }
        public bool CanEdit { get; set; }
        public bool CanCancel { get; set; }
        public List<OrderSeatDto> Seats { get; set; } = new();


    }
}
