using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Shared.AppSettings;

public sealed class InMemoryOptions : IAppOptions
{
    public static string ConfigSectionPath => "InMemoryOptions";

    public bool Database { get; private init; }
    public bool Cache { get; private init; }
}