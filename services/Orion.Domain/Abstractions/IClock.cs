using System;

namespace Orion.Domain.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
}
