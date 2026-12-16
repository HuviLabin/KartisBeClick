using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SeatDto
    {
        public int Id { get; set; }

        public int RowNumber { get; set; }

        public int SeatNumber { get; set; }

        public int ZoneId { get; set; }

        public string ZoneName { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsAccessible { get; set; }

        public bool IsAvailable { get; set; }
    }
}
