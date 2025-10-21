using Microsoft.Extensions.Options;
using NhatDung.Repository.Interfaces;
using NhatDung.Service.Interfaces;
using NhatDung.Service.Models;

namespace NhatDung.Service.Implementations;

public class AuthenticationService : IAuthenticationService
{
    private readonly IAccountRepository _accountRepository;
    private readonly AdminAccountOptions _adminAccount;

    public AuthenticationService(IAccountRepository accountRepository, IOptions<AdminAccountOptions> options)
    {
        _accountRepository = accountRepository;
        _adminAccount = options.Value;
    }

    public async Task<CurrentUser?> LoginAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        email = email.Trim();

        if (string.Equals(email, _adminAccount.Email, StringComparison.OrdinalIgnoreCase)
            && string.Equals(password, _adminAccount.Password, StringComparison.Ordinal))
        {
            return new CurrentUser
            {
                AccountId = null,
                Email = _adminAccount.Email,
                DisplayName = "Administrator",
                Role = UserRole.Admin
            };
        }

        var account = await _accountRepository.GetByEmailAsync(email);
        if (account == null)
        {
            return null;
        }

        if (!string.Equals(account.AccountPassword, password, StringComparison.Ordinal))
        {
            return null;
        }

        if (account.AccountRole is null)
        {
            return null;
        }

        var role = account.AccountRole switch
        {
            1 => UserRole.Staff,
            2 => UserRole.Lecturer,
            _ => (UserRole?)null
        };

        if (role == null)
        {
            return null;
        }

        return new CurrentUser
        {
            AccountId = account.AccountId,
            Email = account.AccountEmail ?? email,
            DisplayName = account.AccountName ?? account.AccountEmail ?? email,
            Role = role.Value
        };
    }
}
