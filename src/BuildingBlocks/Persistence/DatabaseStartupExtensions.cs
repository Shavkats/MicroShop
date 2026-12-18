using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MicroShop.BuildingBlocks.Persistence;

public static class DatabaseStartupExtensions
{
    /// <summary>
    /// Creates the schema if it does not exist, retrying while the database container is still starting.
    /// </summary>
    public static async Task EnsureDatabaseCreatedAsync<TContext>(this WebApplication app, int attempts = 10)
        where TContext : DbContext
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var scope = app.Services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<TContext>();
                await db.Database.EnsureCreatedAsync();
                return;
            }
            catch (Exception ex) when (attempt < attempts)
            {
                app.Logger.LogWarning(ex, "Database not ready (attempt {Attempt}/{Max}); retrying in 3s", attempt, attempts);
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }
}