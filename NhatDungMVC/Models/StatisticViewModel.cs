using NhatDung.Service.Models;

namespace NhatDungMVC.Models;

public class StatisticViewModel
{
    public StatisticViewModel()
    {
        Filter = new Filters.StatisticFilterModel();
    }

    public Filters.StatisticFilterModel Filter { get; set; }

    public List<NewsStatisticItem> Items { get; set; } = new();
}
