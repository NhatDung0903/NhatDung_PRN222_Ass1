using Microsoft.AspNetCore.Http;
using NhatDung.Service.Models;

namespace NhatDungMVC.Infrastructure;

public static class UserContextExtensions
{
    public static CurrentUser? GetCurrentUser(this HttpContext context)
    {
        if (context.Items.TryGetValue(nameof(CurrentUser), out var value) && value is CurrentUser cached)
        {
            return cached;
        }

        return context.Session.GetCurrentUser();
    }
}
