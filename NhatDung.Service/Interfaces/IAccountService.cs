using NhatDung.BusinessObject.Entities;
using NhatDung.Service.Models;

namespace NhatDung.Service.Interfaces;

public interface IAccountService
{
    Task<List<SystemAccount>> GetAllAsync();
    Task<List<SystemAccount>> SearchAsync(string? keyword, int? role);
    Task<SystemAccount?> GetByIdAsync(short id);
    Task<SystemAccount?> GetByEmailAsync(string email);
    Task CreateAsync(SystemAccount account);
    Task UpdateAsync(SystemAccount account);
    Task DeleteAsync(short id);
    Task<SystemAccount?> GetProfileAsync(short id);
    Task UpdateProfileAsync(short id, string name, string? password);
}
