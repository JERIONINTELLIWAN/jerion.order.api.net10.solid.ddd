using System;

namespace Jerion.Order.Shared.Abstractions;

public interface IDateTimeService
{
    DateTime Now { get; }
}