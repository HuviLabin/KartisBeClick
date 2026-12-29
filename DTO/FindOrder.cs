using System.ComponentModel.DataAnnotations;

namespace DTO;

public class FindOrder
{
    [Required, StringLength(20)]
    public string OrderNumber { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;
}
