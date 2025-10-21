using Microsoft.AspNetCore.Mvc.Rendering;
using NhatDungMVC.Models.Dtos;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Models;

public class PublicNewsViewModel
{
    public PublicNewsViewModel()
    {
        Filter = new NewsFilterModel();
    }

    public NewsFilterModel Filter { get; set; }

    public List<SelectListItem> CategoryOptions { get; set; } = new();

    public List<NewsListItemDto> Items { get; set; } = new();
}
