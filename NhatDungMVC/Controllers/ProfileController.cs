using Microsoft.AspNetCore.Mvc;
using NhatDung.Service.Interfaces;
using NhatDung.Service.Models;
using NhatDungMVC.Infrastructure;
using NhatDungMVC.Models;

namespace NhatDungMVC.Controllers;

[AuthorizeRoles(UserRole.Staff, UserRole.Lecturer)]
public class ProfileController : Controller
{
    private readonly IAccountService _accountService;

    public ProfileController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var currentUser = HttpContext.GetCurrentUser();
        if (currentUser?.AccountId == null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var account = await _accountService.GetByIdAsync(currentUser.AccountId.Value);
        if (account == null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var model = new ProfileViewModel
        {
            AccountId = account.AccountId,
            Email = account.AccountEmail ?? string.Empty,
            Name = account.AccountName ?? string.Empty,
            RoleName = account.AccountRole switch
            {
                1 => "Staff",
                2 => "Lecturer",
                _ => "Unknown"
            }
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _accountService.UpdateProfileAsync(model.AccountId, model.Name, model.NewPassword);
            TempData["Success"] = "Profile updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}

