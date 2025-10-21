using Microsoft.AspNetCore.Mvc;
using NhatDung.Service.Interfaces;
using NhatDung.Service.Models;
using NhatDungMVC.Infrastructure;
using NhatDungMVC.Models;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Controllers;

[AuthorizeRoles(UserRole.Admin)]
public class StatisticController : Controller
{
    private readonly INewsService _newsService;

    public StatisticController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StatisticFilterModel filter)
    {
        var items = await _newsService.GetStatisticAsync(filter.DateFrom, filter.DateTo);
        return View(new StatisticViewModel
        {
            Filter = filter,
            Items = items
        });
    }
}
