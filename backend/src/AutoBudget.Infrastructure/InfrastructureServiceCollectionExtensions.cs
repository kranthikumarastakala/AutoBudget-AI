using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using AutoBudget.Core.Interfaces;
using AutoBudget.Infrastructure.Repositories;
using AutoBudget.Infrastructure.Services;
using AutoMapper;

namespace AutoBudget.Infrastructure;

/// <summary>
/// Infrastructure layer service registration extensions
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register repositories
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register authentication and JWT services
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        // Register transaction services
        services.AddScoped<ITransactionCategorizationService, TransactionCategorizationService>();
        services.AddScoped<ISpendingPredictionService, SpendingPredictionService>();

        // Register application services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBankAccountService, BankAccountService>();
        services.AddScoped<ITransactionService, TransactionServiceImpl>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IAiInsightService, AiInsightService>();

        // Register Plaid service
        services.AddScoped<IPlaidService, PlaidService>();

        // Register AutoMapper
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        // Configure HTTP clients for external APIs
        services.AddHttpClient();

        return services;
    }
}
