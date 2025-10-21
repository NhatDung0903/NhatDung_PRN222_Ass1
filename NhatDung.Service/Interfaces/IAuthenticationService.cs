using NhatDung.Service.Models;

namespace NhatDung.Service.Interfaces;

public interface IAuthenticationService
{
    Task<CurrentUser?> LoginAsync(string email, string password);
}
