using System.ComponentModel.DataAnnotations;

namespace NhatDungMVC.Models.Filters;

public class NewsFilterModel
{
    public string? Keyword { get; set; }
    public short? CategoryId { get; set; }
    public bool? Status { get; set; }

    [Display(Name = "From date")]
    [DataType(DataType.Date)]
    public DateTime? DateFrom { get; set; }

    [Display(Name = "To date")]
    [DataType(DataType.Date)]
    public DateTime? DateTo { get; set; }
}
