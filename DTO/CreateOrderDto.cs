using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class CreateOrderDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "יש לבחור הצגה")]
        public int EventId { get; set; }

        [Required(ErrorMessage = "שם מלא הוא שדה חובה")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "שם מלא צריך להכיל 2 עד 50 תווים")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "אימייל הוא שדה חובה")]
        [EmailAddress(ErrorMessage = "כתובת אימייל לא תקינה")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "טלפון הוא שדה חובה")]
        [RegularExpression(@"^0\d{8,9}$", ErrorMessage = "טלפון צריך להכיל 9 או 10 ספרות ולהתחיל ב-0")]
        public string Phone { get; set; } = string.Empty;

        public bool NeedsAccessibility { get; set; }

        public bool TermsAccepted { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "יש לבחור לפחות מושב אחד")]
        public List<int> SeatIds { get; set; } = new();
    }
}
