using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NhatDungMVC.Models.Dtos;

public class NewsFormModel
{
    public string? NewsArticleId { get; set; }

    [Display(Name = "Headline")]
    [Required(ErrorMessage = "Headline is required")]
    [StringLength(150, ErrorMessage = "Headline must be at most 150 characters")]
    public string Headline { get; set; } = string.Empty;

    [Display(Name = "Sub Title")]
    [StringLength(400, ErrorMessage = "Sub title must be at most 400 characters")]
    public string? NewsTitle { get; set; }

    [Display(Name = "Content")]
    public string? NewsContent { get; set; }

    [Display(Name = "Source")]
    [StringLength(400, ErrorMessage = "Source must be at most 400 characters")]
    public string? NewsSource { get; set; }

    [Display(Name = "Category")]
    [Required(ErrorMessage = "Please choose a category")]
    public short CategoryId { get; set; }

    [Display(Name = "Active")]
    public bool NewsStatus { get; set; } = true;

    [Display(Name = "Tags")]
    [Required(ErrorMessage = "Select at least one tag")]
    public List<int> SelectedTagIds { get; set; } = new();
}
