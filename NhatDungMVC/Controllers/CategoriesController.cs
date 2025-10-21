using Microsoft.AspNetCore.Mvc;
using NhatDung.BusinessObject.Entities;
using NhatDung.Service.Interfaces;
using NhatDung.Service.Models;
using NhatDungMVC.Infrastructure;
using NhatDungMVC.Models;
using NhatDungMVC.Models.Dtos;
using NhatDungMVC.Models.Filters;

namespace NhatDungMVC.Controllers;

[AuthorizeRoles(UserRole.Staff)]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CategoryFilterModel filter)
    {
        var model = await BuildViewModelAsync(filter);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Form")] CategoryFormModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["OpenModal"] = "createModal";
            var viewModel = await BuildViewModelAsync(new CategoryFilterModel());
            viewModel.Form = model;
            return View("Index", viewModel);
        }

        try
        {
            var category = new Category
            {
                CategoryName = model.CategoryName,
                CategoryDescription = model.CategoryDescription,
                IsActive = model.IsActive
            };
            await _categoryService.CreateAsync(category);
            TempData["Success"] = "Category created successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormModel model)
    {
        if (model.CategoryId == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            ViewData["OpenModal"] = $"editModal-{model.CategoryId}";
            var viewModel = await BuildViewModelAsync(new CategoryFilterModel());
            viewModel.Form = model;
            return View("Index", viewModel);
        }

        try
        {
            var category = new Category
            {
                CategoryId = model.CategoryId.Value,
                CategoryName = model.CategoryName,
                CategoryDescription = model.CategoryDescription,
                IsActive = model.IsActive
            };
            await _categoryService.UpdateAsync(category);
            TempData["Success"] = "Category updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short id)
    {
        try
        {
            await _categoryService.DeleteAsync(id);
            TempData["Success"] = "Category deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<CategoryManagementViewModel> BuildViewModelAsync(CategoryFilterModel filter)
    {
        var categories = await _categoryService.SearchAsync(filter.Keyword, filter.IsActive);
        return new CategoryManagementViewModel
        {
            Filter = filter,
            Items = categories.Select(ToDto).ToList()
        };
    }

    private static CategoryDto ToDto(Category category)
        => new()
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            CategoryDescription = category.CategoryDescription,
            IsActive = category.IsActive
        };
}


