using System.Text.Json;
using Microsoft.AspNetCore.Http;
using NhatDung.Service.Models;

namespace NhatDungMVC.Infrastructure;

public static class SessionExtensions
{
    private const string UserKey = "CURRENT_USER";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerOptions.Default)
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void SetCurrentUser(this ISession session, CurrentUser user)
    {
        var json = JsonSerializer.Serialize(user, SerializerOptions);
        session.SetString(UserKey, json);
    }

    public static CurrentUser? GetCurrentUser(this ISession session)
    {
        var json = session.GetString(UserKey);
        return string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<CurrentUser>(json, SerializerOptions);
    }

    public static void ClearCurrentUser(this ISession session)
    {
        session.Remove(UserKey);
    }
}
