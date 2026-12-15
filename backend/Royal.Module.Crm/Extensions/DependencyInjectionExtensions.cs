using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Royal.Module.Crm.AppDataContext;
using Royal.Module.Crm.Interfaces;
using Royal.Module.Crm.Services;

namespace Royal.Module.Crm.Extensions;

// Registers CrmDbContext factory and CRM domain services cleanly into either DevHost or RoyalAPI Host
public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddRoyalCrmModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connStr = Environment.GetEnvironmentVariable("CRM_SQL_CONNECTION_STRING")
                      ?? configuration.GetConnectionString("CrmConnection")
                      ?? configuration.GetConnectionString("DefaultConnection");

        services.AddDbContextFactory<CrmDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(connStr))
            {
                options.UseSqlServer(connStr, sql =>
                {
                    sql.MigrationsHistoryTable("__EFMigrationsHistory", "crm");
                    sql.EnableRetryOnFailure(maxRetryCount: 3);
                });
            }
            else
            {
                options.UseInMemoryDatabase("RoyalCrmSandboxInMemory");
            }
        });

        services.AddScoped<ICrmCustomerService, CrmCustomerService>();
        return services;
    }
}
