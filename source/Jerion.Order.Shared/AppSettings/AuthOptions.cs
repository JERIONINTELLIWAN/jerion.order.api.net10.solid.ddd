using Jerion.Order.Shared.Abstractions;
using Jerion.Order.Shared.ValidationAttributes;

namespace Jerion.Order.Shared.AppSettings;

public sealed class AuthOptions : IAppOptions
{
    public static string ConfigSectionPath => "AuthOptions";

    [RequiredGreaterThanZero]
    public int MaximumAttempts { get; private init; }

    [RequiredGreaterThanZero]
    public int SecondsBlocked { get; private init; }

    public static AuthOptions Create(int maximumAttempts, int secondsBlocked)
        => new() { MaximumAttempts = maximumAttempts, SecondsBlocked = secondsBlocked };
}