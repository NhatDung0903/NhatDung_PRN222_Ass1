using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NhatDung.Service.Interfaces;
using NhatDungMVC.Models;
using NhatDungMVC.Models.Dtos;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Controllers;

public class HomeController : Controller
{
    private readonly INewsService _newsService;
    private readonly ICategoryService _categoryService;

    public HomeController(INewsService newsService, ICategoryService categoryService)
    {
        _newsService = newsService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index([FromQuery] NewsFilterModel filter)
    {
        var categories = await _categoryService.GetActiveAsync();
        var news = await _newsService.SearchNewsAsync(filter.Keyword, filter.CategoryId, true, filter.DateFrom, filter.DateTo);

        var model = new PublicNewsViewModel
        {
            Filter = filter,
            CategoryOptions = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            }).ToList(),
            Items = news.Select(ToDto).ToList()
        };

        return View(model);
    }

    public async Task<IActionResult> Detail(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToAction(nameof(Index));
        }

        var article = await _newsService.GetByIdAsync(id);

        if (article == null || article.NewsStatus != true)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(new NewsDetailViewModel
        {
            Article = article
        });
    }

    public IActionResult AccessDenied() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static NewsListItemDto ToDto(NhatDung.BusinessObject.Entities.NewsArticle article)
        => new()
        {
            NewsArticleId = article.NewsArticleId,
            NewsTitle = article.NewsTitle,
            Headline = article.Headline,
            CategoryName = article.Category?.CategoryName,
            CategoryId = article.CategoryId,
            CreatedDate = article.CreatedDate,
            NewsStatus = article.NewsStatus,
            CreatedBy = article.CreatedBy?.AccountName ?? article.CreatedBy?.AccountEmail ?? string.Empty,
            NewsContent = article.NewsContent,
            NewsSource = article.NewsSource,
            Tags = article.NewsTags.Select(nt => nt.Tag?.TagName ?? string.Empty).Where(t => !string.IsNullOrWhiteSpace(t)).ToList(),
            TagIds = article.NewsTags.Select(nt => nt.TagId).ToList()
        };
}
