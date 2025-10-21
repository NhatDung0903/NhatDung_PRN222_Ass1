using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NhatDung.BusinessObject.Entities;
using NhatDung.Service.Interfaces;
using NhatDung.Service.Models;
using NhatDungMVC.Infrastructure;
using NhatDungMVC.Models;
using NhatDungMVC.Models.Dtos;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Controllers;

[AuthorizeRoles(UserRole.Staff)]
public class NewsController : Controller
{
    private readonly INewsService _newsService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;

    public NewsController(INewsService newsService, ICategoryService categoryService, ITagService tagService)
    {
        _newsService = newsService;
        _categoryService = categoryService;
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] NewsFilterModel filter)
    {
        var model = await BuildViewModelAsync(filter);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Form")] NewsFormModel model)
    {
        var currentUser = HttpContext.GetCurrentUser();
        if (currentUser?.AccountId == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            ViewData["OpenModal"] = "createModal";
            var viewModel = await BuildViewModelAsync(new NewsFilterModel());
            viewModel.Form = model;
            return View("Index", viewModel);
        }

        try
        {
            var article = new NewsArticle
            {
                Headline = model.Headline,
                NewsTitle = model.NewsTitle,
                NewsContent = model.NewsContent,
                NewsSource = model.NewsSource,
                CategoryId = model.CategoryId,
                NewsStatus = model.NewsStatus,
                CreatedById = currentUser.AccountId,
                UpdatedById = currentUser.AccountId
            };

            await _newsService.CreateAsync(article, model.SelectedTagIds);
            TempData["Success"] = "News article created successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(NewsFormModel model)
    {
        if (string.IsNullOrWhiteSpace(model.NewsArticleId))
        {
            return RedirectToAction(nameof(Index));
        }

        var currentUser = HttpContext.GetCurrentUser();
        if (currentUser?.AccountId == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            ViewData["OpenModal"] = $"editModal-{model.NewsArticleId}";
            var viewModel = await BuildViewModelAsync(new NewsFilterModel());
            viewModel.Form = model;
            return View("Index", viewModel);
        }

        try
        {
            var existing = await _newsService.GetByIdAsync(model.NewsArticleId);
            if (existing == null)
            {
                TempData["Error"] = "News article not found.";
                return RedirectToAction(nameof(Index));
            }

            existing.Headline = model.Headline;
            existing.NewsTitle = model.NewsTitle;
            existing.NewsContent = model.NewsContent;
            existing.NewsSource = model.NewsSource;
            existing.CategoryId = model.CategoryId;
            existing.NewsStatus = model.NewsStatus;
            existing.UpdatedById = currentUser.AccountId;

            await _newsService.UpdateAsync(existing, model.SelectedTagIds);
            TempData["Success"] = "News article updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var currentUser = HttpContext.GetCurrentUser();
        if (string.IsNullOrWhiteSpace(id) || currentUser?.AccountId == null)
        {
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var article = await _newsService.GetByIdAsync(id);
            if (article == null)
            {
                TempData["Error"] = "News article not found.";
                return RedirectToAction(nameof(Index));
            }

            await _newsService.DeleteAsync(id);
            TempData["Success"] = "News article deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var currentUser = HttpContext.GetCurrentUser();
        if (currentUser?.AccountId == null)
        {
            return RedirectToAction(nameof(Index));
        }

        var history = await _newsService.GetHistoryAsync(currentUser.AccountId.Value);
        var model = new NewsManagementViewModel
        {
            Items = history.Select(ToDto).ToList()
        };
        return View(model);
    }

    private async Task<NewsManagementViewModel> BuildViewModelAsync(NewsFilterModel filter)
    {
        var news = await _newsService.SearchNewsAsync(filter.Keyword, filter.CategoryId, filter.Status, filter.DateFrom, filter.DateTo);

        var categories = await _categoryService.GetActiveAsync();
        var tags = await _tagService.GetAllAsync();

        return new NewsManagementViewModel
        {
            Filter = filter,
            Items = news.Select(ToDto).ToList(),
            CategoryOptions = categories.Select(c => new SelectListItem(c.CategoryName, c.CategoryId.ToString())).ToList(),
            TagOptions = tags.Select(t => new SelectListItem(t.TagName, t.TagId.ToString())).ToList()
        };
    }

    private static NewsListItemDto ToDto(NewsArticle article)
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

