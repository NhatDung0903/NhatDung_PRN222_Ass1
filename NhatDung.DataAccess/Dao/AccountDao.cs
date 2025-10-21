using Microsoft.EntityFrameworkCore;
using NhatDung.BusinessObject;
using NhatDung.BusinessObject.Entities;

namespace NhatDung.DataAccess.Dao;

public sealed class AccountDao
{
    private static readonly Lazy<AccountDao> LazyInstance = new(() => new AccountDao());

    public static AccountDao Instance => LazyInstance.Value;

    private AccountDao()
    {
    }

    public async Task<List<SystemAccount>> GetAllAsync()
    {
        using var context = DbContextFactory.CreateContext();
        return await context.SystemAccounts
            .OrderBy(a => a.AccountId)
            .ToListAsync();
    }

    public async Task<SystemAccount?> GetByIdAsync(short accountId)
    {
        using var context = DbContextFactory.CreateContext();
        return await context.SystemAccounts
            .Include(a => a.CreatedNewsArticles)
            .Include(a => a.UpdatedNewsArticles)
            .FirstOrDefaultAsync(a => a.AccountId == accountId);
    }

    public async Task<SystemAccount?> GetByEmailAsync(string email)
    {
        using var context = DbContextFactory.CreateContext();
        return await context.SystemAccounts
            .FirstOrDefaultAsync(a => a.AccountEmail != null && a.AccountEmail.ToLower() == email.ToLower());
    }

    public async Task<List<SystemAccount>> SearchAsync(string? keyword, int? role)
    {
        using var context = DbContextFactory.CreateContext();
        var query = context.SystemAccounts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim().ToLower();
            query = query.Where(a =>
                (a.AccountName != null && a.AccountName.ToLower().Contains(keyword)) ||
                (a.AccountEmail != null && a.AccountEmail.ToLower().Contains(keyword)));
        }

        if (role.HasValue)
        {
            query = query.Where(a => a.AccountRole == role);
        }

        return await query.OrderBy(a => a.AccountId).ToListAsync();
    }

    public async Task AddAsync(SystemAccount account)
    {
        using var context = DbContextFactory.CreateContext();
        context.SystemAccounts.Add(account);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(SystemAccount account)
    {
        using var context = DbContextFactory.CreateContext();
        context.SystemAccounts.Update(account);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(short accountId)
    {
        using var context = DbContextFactory.CreateContext();
        var entity = await context.SystemAccounts
            .Include(a => a.CreatedNewsArticles)
            .FirstOrDefaultAsync(a => a.AccountId == accountId);

        if (entity == null)
        {
            return;
        }

        if (entity.CreatedNewsArticles.Any())
        {
            throw new InvalidOperationException("Không thể xóa tài khoản vì đã tạo bài viết.");
        }

        context.SystemAccounts.Remove(entity);
        await context.SaveChangesAsync();
    }
}
