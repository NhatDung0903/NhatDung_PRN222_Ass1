using NhatDung.BusinessObject.Entities;

namespace NhatDung.Repository.Interfaces;

public interface IAccountRepository
{
    Task<List<SystemAccount>> GetAllAsync();
    Task<SystemAccount?> GetByIdAsync(short accountId);
    Task<SystemAccount?> GetByEmailAsync(string email);
    Task<List<SystemAccount>> SearchAsync(string? keyword, int? role);
    Task AddAsync(SystemAccount account);
    Task UpdateAsync(SystemAccount account);
    Task DeleteAsync(short accountId);
}
