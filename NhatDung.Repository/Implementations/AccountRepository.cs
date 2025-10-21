using NhatDung.BusinessObject.Entities;
using NhatDung.DataAccess.Dao;
using NhatDung.Repository.Interfaces;

namespace NhatDung.Repository.Implementations;

public class AccountRepository : IAccountRepository
{
    private readonly AccountDao _dao = AccountDao.Instance;

    public Task<List<SystemAccount>> GetAllAsync() => _dao.GetAllAsync();

    public Task<SystemAccount?> GetByIdAsync(short accountId) => _dao.GetByIdAsync(accountId);

    public Task<SystemAccount?> GetByEmailAsync(string email) => _dao.GetByEmailAsync(email);

    public Task<List<SystemAccount>> SearchAsync(string? keyword, int? role) => _dao.SearchAsync(keyword, role);

    public Task AddAsync(SystemAccount account) => _dao.AddAsync(account);

    public Task UpdateAsync(SystemAccount account) => _dao.UpdateAsync(account);

    public Task DeleteAsync(short accountId) => _dao.DeleteAsync(accountId);
}
