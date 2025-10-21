using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using NhatDung.Service.Models;
using NhatDungMVC.Infrastructure;

namespace NhatDungMVC.Infrastructure;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthorizeRolesAttribute : Attribute, IAsyncActionFilter
{
    private readonly UserRole[] _allowedRoles;

    public AuthorizeRolesAttribute(params UserRole[] allowedRoles)
    {
        _allowedRoles = allowedRoles;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var session = context.HttpContext.Session;
        var user = session.GetCurrentUser();

        if (user == null)
        {
            context.Result = new RedirectToRouteResult(new RouteValueDictionary(new
            {
                controller = "Auth",
                action = "Login",
                returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString
            }));
            return;
        }

        if (_allowedRoles.Length > 0 && !_allowedRoles.Contains(user.Role))
        {
            context.Result = new RedirectToRouteResult(new RouteValueDictionary(new
            {
                controller = "Home",
                action = "AccessDenied"
            }));
            return;
        }

        context.HttpContext.Items[nameof(CurrentUser)] = user;
        await next();
    }
}
