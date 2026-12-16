using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class UpdateOrderDto
    {
        [Required(ErrorMessage = "יש להזין מספר הזמנה")]
        [StringLength(20)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "יש להזין את המייל המקורי")]
        [EmailAddress]
        [StringLength(100)]
        public string OriginalEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "שם מלא הוא שדה חובה")]
        [StringLength(50, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "אימייל הוא שדה חובה")]
        [EmailAddress(ErrorMessage = "כתובת מייל לא תקינה")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "טלפון הוא שדה חובה")]
        [RegularExpression(@"^0\d{8,9}$",
            ErrorMessage = "מספר טלפון לא תקין")]
        public string Phone { get; set; } = string.Empty;

        public bool NeedsAccessibility { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "יש לבחור לפחות מושב אחד")]
        public List<int> SeatIds { get; set; } = new();
    }
}
