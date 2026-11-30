using EcommerceBlazor.Data;
using EcommerceBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceBlazor.Services;

public class AdminAuthService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public bool IsAuthenticated { get; private set; }
    public string? AdminUsername { get; private set; }
    public int? AdminId { get; private set; }

    public event Action? OnChange;

    public AdminAuthService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        await using var context = await _dbFactory.CreateDbContextAsync();

        var admin = await context.Admins
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

        if (admin != null)
        {
            IsAuthenticated = true;
            AdminUsername = admin.Username;
            AdminId = admin.Id;
            NotifyStateChanged();
            return true;
        }

        return false;
    }

    public void Logout()
    {
        IsAuthenticated = false;
        AdminUsername = null;
        AdminId = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
