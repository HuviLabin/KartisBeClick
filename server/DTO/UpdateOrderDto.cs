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
    }
}
