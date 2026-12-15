using Microsoft.Extensions.DependencyInjection;
using Zemlya.Data;

namespace Zemlya.Web;

public static class DbScope
{
    public static async Task<T> RunAsync<T>(
        IServiceScopeFactory scopeFactory,
        Func<AppDbContext, Task<T>> action)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await action(db);
    }

    public static async Task RunAsync(
        IServiceScopeFactory scopeFactory,
        Func<AppDbContext, Task> action)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await action(db);
    }
}