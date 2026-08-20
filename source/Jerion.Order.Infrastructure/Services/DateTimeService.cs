using System;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Infrastructure.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime Now => DateTime.Now;
}