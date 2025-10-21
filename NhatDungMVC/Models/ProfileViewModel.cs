using System.ComponentModel.DataAnnotations;

namespace NhatDungMVC.Models;

public class ProfileViewModel
{
    public short AccountId { get; set; }

    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Full Name")]
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Full name must be at most 100 characters")]
    public string Name { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    [Display(Name = "New Password")]
    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }
}
