using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;
using Jerion.Order.Domain.Repositories;
using Jerion.Order.Infrastructure.Data;
using Jerion.Order.Infrastructure.Data.Repositories.Cached;
using Jerion.Order.Infrastructure.Services;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Infrastructure;

[ExcludeFromCodeCoverage]
public static class ConfigureServices
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services) =>
        services
            .AddScoped<IDateTimeService, DateTimeService>()
            .AddScoped<IHashService, BCryptHashService>()
            .AddScoped<ITokenClaimsService, JwtClaimService>()
            .AddScoped<IUnitOfWork, UnitOfWork>();

    public static void AddMemoryCacheService(this IServiceCollection services) =>
        services.AddScoped<ICacheService, MemoryCacheService>();

    public static void AddDistributedCacheService(this IServiceCollection services) =>
        services.AddScoped<ICacheService, DistributedCacheService>();

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // Assembly scanning and decoration extensions for Microsoft.Extensions.DependencyInjection
        // https://github.com/khellang/Scrutor

        var assembly = typeof(ConfigureServices).Assembly;

        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(impl => impl.AssignableTo<IRepository>())
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        // The decorator pattern
        // REF: https://andrewlock.net/adding-decorated-classes-to-the-asp.net-core-di-container-using-scrutor/
        services
            .Decorate<ICidadeRepository, CidadeCachedRepository>()
            .Decorate<IUfRepository, UfCachedRepository>()
            .Decorate<IRegiaoRepository, RegiaoCachedRepository>();

        return services;
    }
}