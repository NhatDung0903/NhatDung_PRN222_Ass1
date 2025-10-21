using Microsoft.AspNetCore.Mvc;
using NhatDung.Service.Interfaces;
using NhatDung.Service.Models;
using NhatDungMVC.Infrastructure;
using NhatDungMVC.Models;

namespace NhatDungMVC.Controllers;

public class AuthController : Controller
{
    private readonly IAuthenticationService _authenticationService;

    public AuthController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        var user = await _authenticationService.LoginAsync(model.Email, model.Password);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Email or password is incorrect");
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        HttpContext.Session.SetCurrentUser(user);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToRoleDefault(user.Role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.ClearCurrentUser();
        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectToRoleDefault(UserRole role)
    {
        return role switch
        {
            UserRole.Admin => RedirectToAction("Index", "Accounts"),
            UserRole.Staff => RedirectToAction("Index", "News"),
            UserRole.Lecturer => RedirectToAction("Index", "Home"),
            _ => RedirectToAction("Index", "Home")
        };
    }
}

