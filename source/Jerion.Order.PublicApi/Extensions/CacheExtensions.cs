using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Jerion.Order.Infrastructure;
using Jerion.Order.Shared.AppSettings;
using Jerion.Order.Shared.Extensions;

namespace Jerion.Order.PublicApi.Extensions;

[ExcludeFromCodeCoverage]
internal static class CacheExtensions
{
    private const string RedisInstanceName = "master";

    internal static IServiceCollection AddCacheService(
        this IServiceCollection services,
        IConfiguration configuration,
        IHealthChecksBuilder healthChecksBuilder)
    {
        var inMemoryOptions = configuration.GetOptions<InMemoryOptions>();
        if (inMemoryOptions.Cache)
        {
            services.AddMemoryCacheService();
            services.AddMemoryCache(memoryOptions => memoryOptions.TrackStatistics = true);
        }
        else
        {
            var connections = configuration.GetOptions<ConnectionStrings>();

            services.AddDistributedCacheService();
            services.AddStackExchangeRedisCache(options =>
            {
                options.InstanceName = RedisInstanceName;
                options.Configuration = connections.Cache;
            });

            healthChecksBuilder.AddRedis(connections.Cache);
        }

        return services;
    }
}