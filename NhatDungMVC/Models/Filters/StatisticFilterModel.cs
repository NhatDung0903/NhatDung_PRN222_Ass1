using System.ComponentModel.DataAnnotations;

namespace NhatDungMVC.Models.Filters;

public class StatisticFilterModel
{
    [Display(Name = "From date")]
    [DataType(DataType.Date)]
    public DateTime? DateFrom { get; set; }

    [Display(Name = "To date")]
    [DataType(DataType.Date)]
    public DateTime? DateTo { get; set; }
}
