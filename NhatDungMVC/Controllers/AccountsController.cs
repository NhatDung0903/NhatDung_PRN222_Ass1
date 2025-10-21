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

[AuthorizeRoles(UserRole.Admin)]
public class AccountsController : Controller
{
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] AccountFilterModel filter)
    {
        var model = await BuildViewModelAsync(filter);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Form")] AccountFormModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["OpenModal"] = "createModal";
            var viewModel = await BuildViewModelAsync(new AccountFilterModel());
            viewModel.Form = model;
            return View("Index", viewModel);
        }

        try
        {
            var account = new SystemAccount
            {
                AccountName = model.AccountName,
                AccountEmail = model.AccountEmail,
                AccountRole = model.AccountRole,
                AccountPassword = model.AccountPassword
            };
            await _accountService.CreateAsync(account);
            TempData["Success"] = "Account created successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AccountFormModel model)
    {
        if (model.AccountId == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            ViewData["OpenModal"] = $"editModal-{model.AccountId}";
            var viewModel = await BuildViewModelAsync(new AccountFilterModel());
            viewModel.Form = model;
            return View("Index", viewModel);
        }

        try
        {
            var account = new SystemAccount
            {
                AccountId = model.AccountId.Value,
                AccountName = model.AccountName,
                AccountEmail = model.AccountEmail,
                AccountRole = model.AccountRole,
                AccountPassword = model.AccountPassword
            };
            await _accountService.UpdateAsync(account);
            TempData["Success"] = "Account updated successfully.";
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
            await _accountService.DeleteAsync(id);
            TempData["Success"] = "Account deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<AccountManagementViewModel> BuildViewModelAsync(AccountFilterModel filter)
    {
        var accounts = await _accountService.SearchAsync(filter.Keyword, filter.Role);
        return new AccountManagementViewModel
        {
            Filter = filter,
            Items = accounts.Select(ToDto).ToList(),
            RoleOptions = BuildRoleOptions()
        };
    }

    private static AccountDto ToDto(SystemAccount account)
        => new()
        {
            AccountId = account.AccountId,
            Name = account.AccountName ?? string.Empty,
            Email = account.AccountEmail ?? string.Empty,
            Role = account.AccountRole,
            RoleName = account.AccountRole switch
            {
                1 => "Staff",
                2 => "Lecturer",
                _ => "Unknown"
            }
        };

    private static List<SelectListItem> BuildRoleOptions()
        => new()
        {
            new SelectListItem("All", string.Empty),
            new SelectListItem("Staff", "1"),
            new SelectListItem("Lecturer", "2")
        };
}


