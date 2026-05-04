using Orion.Domain.Abstractions;
using System;

namespace Orion.Infrastructure.Services;

public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
