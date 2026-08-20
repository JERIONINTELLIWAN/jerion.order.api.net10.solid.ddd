using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Jerion.Order.Shared.Abstractions;
using Jerion.Order.Shared.AppSettings;

namespace Jerion.Order.Shared;

[ExcludeFromCodeCoverage]
public static class ConfigureServices
{
    public static IServiceCollection ConfigureAppSettings(this IServiceCollection services) =>
        services
            .AddOptionsWithValidation<AuthOptions>()
            .AddOptionsWithValidation<CacheOptions>()
            .AddOptionsWithValidation<ConnectionStrings>()
            .AddOptionsWithValidation<InMemoryOptions>()
            .AddOptionsWithValidation<JwtOptions>();

    private static IServiceCollection AddOptionsWithValidation<TOptions>(this IServiceCollection services)
        where TOptions : class, IAppOptions
    {
        return services
            .AddOptions<TOptions>()
            .BindConfiguration(TOptions.ConfigSectionPath, binderOptions => binderOptions.BindNonPublicProperties = true)
            .ValidateDataAnnotations()
            .ValidateOnStart()
            .Services;
    }
}