using NhatDung.BusinessObject.Entities;
using NhatDung.Repository.Interfaces;
using NhatDung.Service.Interfaces;

namespace NhatDung.Service.Implementations;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;

    public AccountService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public Task<List<SystemAccount>> GetAllAsync() => _accountRepository.GetAllAsync();

    public Task<List<SystemAccount>> SearchAsync(string? keyword, int? role) => _accountRepository.SearchAsync(keyword, role);

    public Task<SystemAccount?> GetByIdAsync(short id) => _accountRepository.GetByIdAsync(id);

    public Task<SystemAccount?> GetByEmailAsync(string email) => _accountRepository.GetByEmailAsync(email);

    public async Task CreateAsync(SystemAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        if (string.IsNullOrWhiteSpace(account.AccountEmail))
        {
            throw new ArgumentException("Email không được bỏ trống", nameof(account));
        }

        var duplicated = await _accountRepository.GetByEmailAsync(account.AccountEmail);
        if (duplicated != null)
        {
            throw new InvalidOperationException("Email đã tồn tại trong hệ thống.");
        }

        var accounts = await _accountRepository.GetAllAsync();
        var nextId = accounts.Count == 0 ? (short)1 : (short)(accounts.Max(a => a.AccountId) + 1);
        account.AccountId = nextId;

        await _accountRepository.AddAsync(account);
    }

    public async Task UpdateAsync(SystemAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        var existing = await _accountRepository.GetByIdAsync(account.AccountId);
        if (existing == null)
        {
            throw new InvalidOperationException("Tài khoản không tồn tại.");
        }

        if (!string.IsNullOrWhiteSpace(account.AccountEmail))
        {
            var duplicated = await _accountRepository.GetByEmailAsync(account.AccountEmail);
            if (duplicated != null && duplicated.AccountId != account.AccountId)
            {
                throw new InvalidOperationException("Email đã tồn tại trong hệ thống.");
            }
        }

        existing.AccountName = account.AccountName;
        existing.AccountEmail = account.AccountEmail;
        existing.AccountRole = account.AccountRole;
        if (!string.IsNullOrWhiteSpace(account.AccountPassword))
        {
            existing.AccountPassword = account.AccountPassword;
        }

        await _accountRepository.UpdateAsync(existing);
    }

    public Task DeleteAsync(short id) => _accountRepository.DeleteAsync(id);

    public Task<SystemAccount?> GetProfileAsync(short id) => _accountRepository.GetByIdAsync(id);

    public async Task UpdateProfileAsync(short id, string name, string? password)
    {
        var profile = await _accountRepository.GetByIdAsync(id) ?? throw new InvalidOperationException("Tài khoản không tồn tại.");
        profile.AccountName = name;
        if (!string.IsNullOrWhiteSpace(password))
        {
            profile.AccountPassword = password;
        }

        await _accountRepository.UpdateAsync(profile);
    }
}
