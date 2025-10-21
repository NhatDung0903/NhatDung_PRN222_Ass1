using System.ComponentModel.DataAnnotations;

namespace NhatDungMVC.Models.Dtos;

public class CategoryFormModel
{
    public short? CategoryId { get; set; }

    [Display(Name = "Category Name")]
    [Required(ErrorMessage = "Category name is required")]
    [StringLength(100, ErrorMessage = "Category name must be at most 100 characters")]
    public string CategoryName { get; set; } = string.Empty;

    [Display(Name = "Description")]
    [Required(ErrorMessage = "Description is required")]
    [StringLength(250, ErrorMessage = "Description must be at most 250 characters")]
    public string CategoryDescription { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
