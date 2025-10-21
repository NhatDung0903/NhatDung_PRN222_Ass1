using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NhatDungMVC.Models.Dtos;

public class AccountFormModel : IValidatableObject
{
    public short? AccountId { get; set; }

    [Display(Name = "Full Name")]
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Full name must be at most 100 characters")]
    public string AccountName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is invalid")]
    public string AccountEmail { get; set; } = string.Empty;

    [Display(Name = "Role")]
    [Range(1, 2, ErrorMessage = "Role is invalid")]
    public int AccountRole { get; set; } = 1;

    [Display(Name = "Password")]
    [DataType(DataType.Password)]
    public string? AccountPassword { get; set; }

    public bool IsNew => !AccountId.HasValue;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsNew && string.IsNullOrWhiteSpace(AccountPassword))
        {
            yield return new ValidationResult("Password is required", new[] { nameof(AccountPassword) });
        }
    }
}
