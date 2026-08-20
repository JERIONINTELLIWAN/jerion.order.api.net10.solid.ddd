using Jerion.Order.Shared.Abstractions;
using Jerion.Order.Shared.ValidationAttributes;

namespace Jerion.Order.Shared.AppSettings;

public sealed class CacheOptions : IAppOptions
{
    public static string ConfigSectionPath => "CacheOptions";

    [RequiredGreaterThanZero]
    public int AbsoluteExpirationInHours { get; private init; }

    [RequiredGreaterThanZero]
    public int SlidingExpirationInSeconds { get; private init; }
}