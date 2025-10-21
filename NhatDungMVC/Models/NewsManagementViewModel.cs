using Microsoft.AspNetCore.Mvc.Rendering;
using NhatDungMVC.Models.Dtos;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Models;

public class NewsManagementViewModel
{
    public NewsManagementViewModel()
    {
        Filter = new NewsFilterModel();
        Form = new NewsFormModel();
    }

    public NewsFilterModel Filter { get; set; }

    public List<NewsListItemDto> Items { get; set; } = new();

    public List<SelectListItem> CategoryOptions { get; set; } = new();

    public List<SelectListItem> TagOptions { get; set; } = new();

    public NewsFormModel Form { get; set; }
}
