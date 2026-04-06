using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AutoBudget.Data;

namespace AutoBudget.Data;

/// <summary>
/// Data layer service registration extensions
/// </summary>
public static class DataServiceCollectionExtensions
{
    public static IServiceCollection AddDataServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        services.AddDbContext<AutoBudgetDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(AutoBudgetDbContext).Assembly.FullName);
                sqlOptions.CommandTimeout(30);
            }));

        return services;
    }
}
